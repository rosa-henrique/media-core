using MediaCore.Domain.Users;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace MediaCore.Infrastructure.Security;

internal sealed class IdentityPasswordHasher : MediaCore.Domain.Users.IPasswordHasher
{
    private static readonly object HashOwner = new();
    private readonly PasswordHasher<object> _hasher = new(Options.Create(new PasswordHasherOptions
    {
        CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV3,
        IterationCount = 600_000,
    }));

    public string Hash(string password) => _hasher.HashPassword(HashOwner, password);

    public PasswordVerification Verify(string hash, string password) =>
        _hasher.VerifyHashedPassword(HashOwner, hash, password) switch
        {
            PasswordVerificationResult.Failed => PasswordVerification.Failed,
            PasswordVerificationResult.Success => PasswordVerification.Success,
            PasswordVerificationResult.SuccessRehashNeeded => PasswordVerification.SuccessRehashNeeded,
            _ => throw new InvalidOperationException("Unknown password verification result."),
        };
}
