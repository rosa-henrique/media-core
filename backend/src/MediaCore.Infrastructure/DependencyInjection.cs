using Aspire.ClickHouse.Driver;

using MediaCore.Domain.Users;
using MediaCore.Infrastructure.Persistence;
using MediaCore.Infrastructure.Security;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MediaCore.Infrastructure;

public static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        builder.AddDatabaseContexts();
        builder.AddAnalyticsDatabase();
        builder.Services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
        return builder;
    }

    public static IHostApplicationBuilder AddAnalyticsDatabase(this IHostApplicationBuilder builder)
    {
        builder.AddClickHouseDataSource("mediacore-analytics");
        return builder;
    }

    public static IHostApplicationBuilder AddDatabaseContexts(this IHostApplicationBuilder builder)
    {
        builder.AddSqlServerDbContext<ContentDbContext>(
            "contentdb",
            configureDbContextOptions: options =>
                options.UseSqlServer(sqlServerOptions =>
                    sqlServerOptions.MigrationsAssembly("MediaCore.DatabaseMigrator")));

        builder.AddSqlServerDbContext<ManagementDbContext>(
            "managementdb",
            configureDbContextOptions: options =>
                options.UseSqlServer(sqlServerOptions =>
                    sqlServerOptions.MigrationsAssembly("MediaCore.DatabaseMigrator")));

        return builder;
    }
}
