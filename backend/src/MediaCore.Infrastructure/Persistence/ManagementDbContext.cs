using MediaCore.Domain.Users;

using Microsoft.EntityFrameworkCore;

namespace MediaCore.Infrastructure.Persistence;

public sealed class ManagementDbContext(DbContextOptions<ManagementDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ManagementDbContext).Assembly, IsManagementConfiguration);
    }

    private static bool IsManagementConfiguration(Type type) =>
        string.Equals(type.Namespace, "MediaCore.Infrastructure.Persistence.Configurations.Management", StringComparison.Ordinal);
}
