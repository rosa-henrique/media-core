using Aspire.ClickHouse.Driver;

using MediaCore.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace MediaCore.Infrastructure;

public static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        builder.AddMediaCoreDbContext();
        builder.AddClickHouseDataSource("mediacore-analytics");
        return builder;
    }

    public static IHostApplicationBuilder AddMediaCoreDbContext(this IHostApplicationBuilder builder)
    {
        builder.AddSqlServerDbContext<MediaCoreDbContext>(
            "mediacore",
            configureDbContextOptions: options =>
                options.UseSqlServer(sqlServerOptions =>
                    sqlServerOptions.MigrationsAssembly("MediaCore.DatabaseMigrator")));

        return builder;
    }
}
