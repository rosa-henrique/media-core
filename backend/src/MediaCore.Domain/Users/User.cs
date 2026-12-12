using MediaCore.Domain.Common;
using MediaCore.Errors;

namespace MediaCore.Domain.Users;

public class User : Entity
{
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public PasswordHash Password { get; private set; } = null!;

    private User() { }

    public static Result<User> Create(string? name, string? email, PasswordHash? password)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Error.Validation("User.Name.Required", "O nome é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return Error.Validation("User.Email.Required", "O e-mail é obrigatório.");
        }

        if (password is null)
        {
            return Error.Validation("User.Password.Required", "A senha é obrigatória.");
        }

        return new User { Name = name.Trim(), Email = email.Trim(), Password = password };
    }
}
