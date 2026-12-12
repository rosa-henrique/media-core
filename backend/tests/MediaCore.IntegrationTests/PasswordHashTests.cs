using MediaCore.Domain.Users;
using MediaCore.Errors;
using MediaCore.Infrastructure;
using MediaCore.Infrastructure.Persistence;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace MediaCore.IntegrationTests;

public sealed class PasswordHashTests
{
    [Fact]
    public void HashingUsesUniqueSaltsAndVerifiesPasswords()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["ConnectionStrings:contentdb"] = "Server=localhost;Database=content_test;Trusted_Connection=True;TrustServerCertificate=True",
            ["ConnectionStrings:managementdb"] = "Server=localhost;Database=management_test;Trusted_Connection=True;TrustServerCertificate=True",
            ["ConnectionStrings:mediacore-analytics"] = "Host=localhost;Database=analytics",
        });
        builder.AddInfrastructure();
        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var context = scope.ServiceProvider.GetRequiredService<ManagementDbContext>();
        const string password = "test-password";
        var first = GetValue(PasswordHash.Create(password, hasher));
        var second = GetValue(PasswordHash.Create(password, hasher));
        var firstUser = GetValue(User.Create("First", "first@example.test", first));
        var secondUser = GetValue(User.Create("Second", "second@example.test", second));
        context.Users.AddRange(firstUser, secondUser);

        string? firstHash = context.Entry(firstUser).Reference(user => user.Password).TargetEntry!.Property<string>("_hash").CurrentValue;
        string? secondHash = context.Entry(secondUser).Reference(user => user.Password).TargetEntry!.Property<string>("_hash").CurrentValue;
        Assert.NotNull(firstHash);
        Assert.NotNull(secondHash);
        Assert.NotEqual(password, firstHash, StringComparer.Ordinal);
        Assert.NotEqual(firstHash, secondHash, StringComparer.Ordinal);
        Assert.Equal(PasswordVerification.Success, first.Verify(password, hasher));
        Assert.Equal(PasswordVerification.Failed, first.Verify("wrong-password", hasher));
        Assert.Equal(PasswordVerification.Failed, first.Verify(null, hasher));

        var passwordType = context.Model.FindEntityType(typeof(PasswordHash))!;
        object?[] values = new object?[passwordType.GetProperties().Count()];
        values[passwordType.FindPrimaryKey()!.Properties[0].GetIndex()] = firstUser.Id;
        values[passwordType.FindProperty("_hash")!.GetIndex()] = firstHash;
        var materializer = context.GetService<IStructuralTypeMaterializerSource>().GetMaterializer(passwordType);
        var restored = Assert.IsType<PasswordHash>(materializer(new MaterializationContext(new ValueBuffer(values), context)));
        Assert.Equal(first, restored);
        Assert.NotEqual(first, second);
        Assert.DoesNotContain(firstHash, first.ToString(), StringComparison.Ordinal);
        Assert.Equal(PasswordVerification.Success, restored.Verify(password, hasher));

        var oldHasher = new PasswordHasher<object>(Options.Create(new PasswordHasherOptions { IterationCount = 100_000 }));
        string oldHash = oldHasher.HashPassword(new object(), password);
        Assert.Equal(PasswordVerification.SuccessRehashNeeded, hasher.Verify(oldHash, password));
    }

    private static TValue GetValue<TValue>(Result<TValue> result) where TValue : class =>
        Assert.IsType<TValue>(result.Resolve(value => (TValue?)value, _ => null));
}
