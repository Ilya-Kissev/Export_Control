using ExportControlServer.Auth;
using ExportControlServer.Business;
using ExportControlServer.Data;
using ExportControlServer.Health;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.RateLimiting;
using System.Security.Cryptography.X509Certificates;

namespace ExportControlServer;

public static class ServerApplication
{
    public static WebApplication Build(string[] args, Action<WebApplicationBuilder>? configure = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            ApplicationName = typeof(ServerApplication).Assembly.FullName,
            ContentRootPath = AppContext.BaseDirectory
        });
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.Limits.MaxRequestBodySize = 1024 * 1024;
            string? thumbprint = builder.Configuration["ServerCertificateThumbprint"];
            if (!string.IsNullOrEmpty(thumbprint))
            {
                using var store = new X509Store(StoreName.My, builder.Configuration.GetValue<bool>("MachineCertificate") ? StoreLocation.LocalMachine : StoreLocation.CurrentUser);
                store.Open(OpenFlags.ReadOnly);
                var certificate = store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, validOnly: false)
                    .OfType<X509Certificate2>().FirstOrDefault(certificate => certificate.HasPrivateKey
                        && certificate.NotBefore.ToUniversalTime() <= DateTime.UtcNow && certificate.NotAfter.ToUniversalTime() > DateTime.UtcNow)
                    ?? throw new InvalidOperationException("Server certificate with a valid private key was not found in the selected certificate store.");
                options.ConfigureHttpsDefaults(https => https.ServerCertificate = certificate);
            }
        });
        builder.Logging.AddSimpleConsole(options =>
        {
            options.SingleLine = true;
            options.UseUtcTimestamp = true;
            options.TimestampFormat = "yyyy-MM-dd HH:mm:ss 'UTC' ";
        });
        builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier);
        builder.Services.AddExceptionHandler<DatabaseExceptionHandler>();
        builder.Services.Configure<ExceptionHandlerOptions>(options => options.StatusCodeSelector = exception =>
            exception is BadHttpRequestException badRequest ? badRequest.StatusCode : 500);
        builder.Services.AddSingleton<PasswordService>();
        builder.Services.AddSingleton<DatabaseConnections>();
        builder.Services.AddScoped<IAuthStore, MySqlAuthStore>();
        builder.Services.AddScoped<AuthService>();
        builder.Services.AddScoped<UserAdministrationStore>();
        builder.Services.AddSingleton<OperationCatalog>();
        builder.Services.AddScoped<BusinessStore>();
        builder.Services.AddAuthentication(SessionAuthenticationHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>(SessionAuthenticationHandler.SchemeName, _ => { });
        builder.Services.AddAuthorization(options => options.AddPolicy("materials.view", policy =>
            policy.RequireAuthenticatedUser().RequireClaim("permission", "materials.view")));
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 20,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));
        });
        builder.Services.AddHealthChecks().AddCheck<DatabaseReadinessCheck>("database", tags: ["ready"],
            timeout: TimeSpan.FromSeconds(5));
        configure?.Invoke(builder);

        var app = builder.Build();
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.Use(async (context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/api")) context.Response.Headers.CacheControl = "no-store";
            bool localDevelopment = app.Environment.IsDevelopment()
                && context.Connection.RemoteIpAddress is { } address && IPAddress.IsLoopback(address);
            if (context.Request.Path.StartsWithSegments("/api") && !context.Request.IsHttps && !localDevelopment)
            {
                await Results.Problem(statusCode: 400, title: "Для подключения к API требуется HTTPS.").ExecuteAsync(context);
                return;
            }
            await next(context);
        });
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();

        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            Predicate = _ => false,
            ResponseWriter = WriteHealthResponse
        }).WithMetadata(new HttpMethodMetadata([HttpMethods.Get, HttpMethods.Head])).AllowAnonymous();
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = registration => registration.Tags.Contains("ready"),
            ResponseWriter = WriteHealthResponse
        }).WithMetadata(new HttpMethodMetadata([HttpMethods.Get, HttpMethods.Head])).AllowAnonymous();

        var api = app.MapGroup("/api").RequireAuthorization();
        api.MapBusiness();
        api.MapPost("/admin/users/list", async Task<IResult> (ClaimsPrincipal user, UserAdministrationStore store, CancellationToken cancellationToken) =>
            !user.HasClaim("permission", "users.manage") ? Results.Forbid() : Results.Ok(await store.GetAsync(cancellationToken)));
        api.MapPost("/admin/users/save", async Task<IResult> (ExportControl.Contracts.UserSave request, ClaimsPrincipal user, UserAdministrationStore store, CancellationToken cancellationToken) =>
            !user.HasClaim("permission", "users.manage") ? Results.Forbid() : Results.Ok(await store.SaveAsync(request,
                long.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!, System.Globalization.CultureInfo.InvariantCulture), cancellationToken)));
        api.MapPost("/auth/login", async Task<IResult> (LoginRequest request, AuthService auth, CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Login) || request.Login.Length > 64
                || !Regex.IsMatch(request.Login.Trim(), "^[A-Za-z0-9._-]{3,64}$", RegexOptions.CultureInvariant)
                || string.IsNullOrEmpty(request.Password) || request.Password.Length > 256)
                return Results.Problem(statusCode: 400, title: "Укажите логин и пароль. Логин: 3–64 латинских символа, цифры, точка, дефис или подчёркивание.");
            var result = await auth.LoginAsync(request, cancellationToken);
            return result is null
                ? Results.Problem(statusCode: 401, title: "Неверный логин или пароль.")
                : Results.Ok(result);
        }).AllowAnonymous().RequireRateLimiting("login");
        api.MapGet("/auth/me", (ClaimsPrincipal user) => Results.Ok(ProfileFromClaims(user)));
        api.MapPost("/auth/logout", async (HttpContext context, IAuthStore store, CancellationToken cancellationToken) =>
        {
            string token = context.Request.Headers.Authorization.ToString()[7..];
            await store.RevokeSessionAsync(AuthService.HashToken(token), cancellationToken);
            return Results.NoContent();
        });
        api.MapGet("/materials", async (IAuthStore store, CancellationToken cancellationToken) =>
            Results.Ok(await store.GetMaterialsAsync(cancellationToken))).RequireAuthorization("materials.view");
        return app;
    }

    private static UserProfile ProfileFromClaims(ClaimsPrincipal user) => new(
        long.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!, System.Globalization.CultureInfo.InvariantCulture),
        user.Identity!.Name!, user.FindFirstValue("display_name")!,
        user.FindAll("permission").Select(claim => claim.Value).ToArray());

    private static Task WriteHealthResponse(HttpContext context, HealthReport report) =>
        context.Response.WriteAsJsonAsync(new { status = report.Status == HealthStatus.Healthy ? "ok" : "error" },
            cancellationToken: context.RequestAborted);
}
