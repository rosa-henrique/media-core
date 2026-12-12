using MediaCore.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace MediaCore.DatabaseMigrator;

public sealed class Worker(
    IServiceScopeFactory serviceScopeFactory,
    ClickHouseSchemaInitializer clickHouseSchemaInitializer,
    IHostApplicationLifetime hostApplicationLifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var scope = serviceScopeFactory.CreateAsyncScope();

        await using (scope.ConfigureAwait(false))
        {
            var contentDb = scope.ServiceProvider.GetRequiredService<ContentDbContext>();
            var managementDb = scope.ServiceProvider.GetRequiredService<ManagementDbContext>();
            await contentDb.Database.MigrateAsync(stoppingToken).ConfigureAwait(false);
            await managementDb.Database.MigrateAsync(stoppingToken).ConfigureAwait(false);
        }

        await clickHouseSchemaInitializer.InitializeAsync(stoppingToken).ConfigureAwait(false);

        hostApplicationLifetime.StopApplication();
    }
}
