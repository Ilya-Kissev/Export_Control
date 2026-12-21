namespace ExportControlServer.Auth;

public sealed record AppUser(long UserId, string Login, string DisplayName,
    string PasswordHash, bool IsActive);
public sealed record UserProfile(long UserId, string Login, string DisplayName,
    IReadOnlyList<string> Permissions);
public sealed record LoginRequest(string? Login, string? Password);
public sealed record LoginResponse(string AccessToken, string TokenType,
    DateTime ExpiresAtUtc, UserProfile User);
public sealed record MaterialItem(int MaterialId, string Heading,
    string? DateReceipt, string? DateOfficial);

public interface IAuthStore
{
    Task<AppUser?> FindUserAsync(string normalizedLogin, CancellationToken cancellationToken);
    Task<DateTime?> CreateSessionAsync(long userId, byte[] tokenHash, CancellationToken cancellationToken);
    Task<UserProfile?> FindSessionAsync(byte[] tokenHash, CancellationToken cancellationToken);
    Task RevokeSessionAsync(byte[] tokenHash, CancellationToken cancellationToken);
    Task<IReadOnlyList<MaterialItem>> GetMaterialsAsync(CancellationToken cancellationToken);
}
