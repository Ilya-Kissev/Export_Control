using ExportControl.Contracts;
using System.Security.Claims;

namespace ExportControlServer.Business;

public static class BusinessEndpoints
{
    public static void MapBusiness(this RouteGroupBuilder api)
    {
        api.MapPost("/data/{key}", async Task<IResult> (string key, OperationRequest request, ClaimsPrincipal user,
            OperationCatalog catalog, BusinessStore store, CancellationToken cancellationToken) =>
        {
            var operation = catalog.Public(key);
            if (operation is null) return Results.NotFound();
            if (!operation.Permissions.Any(permission => user.HasClaim("permission", permission))) return Results.Forbid();
            BusinessStore.ValidateParameters(operation, request);
            return operation.Write
                ? Results.Ok(await store.ExecuteAsync(operation, request, Actor(user), cancellationToken))
                : Results.Ok(await store.QueryAsync(operation, request, cancellationToken));
        });
        api.MapPost("/business/materials", async Task<IResult> (MaterialSave request, ClaimsPrincipal user, BusinessStore store, CancellationToken cancellationToken) =>
            !user.HasClaim("permission", "materials.edit") ? Results.Forbid()
                : Results.Ok(await store.SaveMaterialAsync(request, Actor(user), cancellationToken)));
        api.MapPost("/business/commissions", async Task<IResult> (CommissionSave request, ClaimsPrincipal user, BusinessStore store, CancellationToken cancellationToken) =>
            request.Family is not ("ec" or "vkek") ? Results.BadRequest()
                : !user.HasClaim("permission", request.Family + ".edit") ? Results.Forbid()
                : Results.Ok(await store.SaveCommissionAsync(request, Actor(user), cancellationToken)));
        api.MapPost("/business/control-lists", async Task<IResult> (ControlListSave request, ClaimsPrincipal user, BusinessStore store, CancellationToken cancellationToken) =>
            !user.HasClaim("permission", "directories.edit") ? Results.Forbid()
                : Results.Ok(await store.CreateControlListAsync(request, Actor(user), cancellationToken)));
    }
    private static long Actor(ClaimsPrincipal user) => long.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!, System.Globalization.CultureInfo.InvariantCulture);
}
