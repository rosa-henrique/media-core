using MediaCore.DatabaseMigrator;
using MediaCore.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.AddDatabaseContexts();
builder.AddAnalyticsDatabase();
builder.Services.AddSingleton<ClickHouseSchemaInitializer>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.RunAsync().ConfigureAwait(false);
