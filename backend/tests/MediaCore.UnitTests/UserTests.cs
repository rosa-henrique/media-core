using MediaCore.Domain.Users;
using MediaCore.Errors;

namespace MediaCore.UnitTests;

public sealed class UserTests
{
    [Fact]
    public void CreateValidatesRequiredValuesAndNormalizesWhitespace()
    {
        var password = GetValue(PasswordHash.Create("example-password", new TestPasswordHasher()));

        AssertValidation(User.Create(null, "user@example.test", password), "User.Name.Required");
        AssertValidation(User.Create("Name", " ", password), "User.Email.Required");
        AssertValidation(User.Create("Name", "user@example.test", null), "User.Password.Required");

        var user = GetValue(User.Create(" Name ", " user@example.test ", password));
        Assert.Equal("Name", user.Name);
        Assert.Equal("user@example.test", user.Email);
        Assert.Same(password, user.Password);
        Assert.NotEqual(Guid.Empty, user.Id);
    }

    [Fact]
    public void PasswordRejectsEmptyOrExcessivelyLongInput()
    {
        var hasher = new TestPasswordHasher();

        AssertValidation(PasswordHash.Create(" ", hasher), "User.Password.Required");
        AssertValidation(PasswordHash.Create(new string('x', 1025), hasher), "User.Password.TooLong");
    }

    private static TValue GetValue<TValue>(Result<TValue> result) where TValue : class =>
        Assert.IsType<TValue>(result.Resolve(value => (TValue?)value, _ => null));

    private static void AssertValidation<TValue>(Result<TValue> result, string code)
    {
        var errors = result.Resolve(_ => (IReadOnlyList<Error>?)null, failure => failure);
        Assert.NotNull(errors);
        var error = Assert.Single(errors);
        Assert.Equal(code, error.Code);
        Assert.Equal(ErrorType.Validation, error.Type);
    }

    private sealed class TestPasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => "test-hash";

        public PasswordVerification Verify(string hash, string password) => PasswordVerification.Failed;
    }
}
