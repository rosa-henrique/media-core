using MediaCore.Errors;

namespace MediaCore.Domain.Users;

public sealed record PasswordHash
{
    private readonly string _hash = null!;

    private PasswordHash() { }

    private PasswordHash(string hash) => _hash = hash;

    public static Result<PasswordHash> Create(string? password, IPasswordHasher hasher)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return Error.Validation("User.Password.Required", "A senha é obrigatória.");
        }

        if (password.Length > 1024)
        {
            return Error.Validation("User.Password.TooLong", "A senha deve ter no máximo 1024 caracteres.");
        }

        return new PasswordHash(hasher.Hash(password));
    }

    public PasswordVerification Verify(string? password, IPasswordHasher hasher) =>
        string.IsNullOrEmpty(password)
            ? PasswordVerification.Failed
            : hasher.Verify(_hash, password);
}
