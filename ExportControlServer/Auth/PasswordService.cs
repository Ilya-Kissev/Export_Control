using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;

namespace ExportControlServer.Auth;

public sealed class PasswordService
{
    private readonly PasswordHasher<object> hasher = new();
    private readonly object subject = new();
    private readonly string dummyHash;

    public PasswordService() => dummyHash = Hash(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));

    public string Hash(string password) => hasher.HashPassword(subject, password);

    public bool Verify(AppUser? user, string password)
    {
        try
        {
            var result = hasher.VerifyHashedPassword(subject, user?.PasswordHash ?? dummyHash, password);
            return user is { IsActive: true } && result != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
