using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;
using System.Text;

namespace ExportControlServer.Auth;

public sealed class AuthService(IAuthStore store, PasswordService passwords)
{
    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        string login = request.Login!.Trim().ToUpperInvariant();
        var user = await store.FindUserAsync(login, cancellationToken);
        if (!passwords.Verify(user, request.Password!))
            return null;

        string token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        byte[] tokenHash = HashToken(token);
        DateTime? expires = await store.CreateSessionAsync(user!.UserId, tokenHash, cancellationToken);
        if (expires is null)
            return null;

        var profile = await store.FindSessionAsync(tokenHash, cancellationToken);
        if (profile is null)
        {
            await store.RevokeSessionAsync(tokenHash, cancellationToken);
            return null;
        }

        return new LoginResponse(token, "Bearer", expires.Value, profile);
    }

    public static byte[] HashToken(string token) => SHA256.HashData(Encoding.UTF8.GetBytes(token));
}
