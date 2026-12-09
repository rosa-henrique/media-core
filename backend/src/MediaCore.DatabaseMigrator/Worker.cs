using MediaCore.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace MediaCore.DatabaseMigrator;

public sealed class Worker(
    IServiceScopeFactory serviceScopeFactory,
    IHostApplicationLifetime hostApplicationLifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var scope = serviceScopeFactory.CreateAsyncScope();

        await using (scope.ConfigureAwait(false))
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<MediaCoreDbContext>();

            await dbContext.Database.MigrateAsync(stoppingToken).ConfigureAwait(false);
        }

        hostApplicationLifetime.StopApplication();
    }
}
