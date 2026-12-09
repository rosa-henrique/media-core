using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sqlserver")
    .WithLifetime(ContainerLifetime.Persistent);
var database = sqlServer.AddDatabase("mediacore");
var kafka = builder.AddKafka("kafka")
    .WithLifetime(ContainerLifetime.Persistent);
var clickhouse = builder.AddClickHouse("clickhouse")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);
var analyticsDatabase = clickhouse.AddDatabase("mediacore-analytics");
var seq = builder.AddSeq("seq")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithEnvironment("ACCEPT_EULA", "Y");

var databaseMigrator = builder.AddDotnetProject(
        "database-migrator",
        "../MediaCore.DatabaseMigrator/MediaCore.DatabaseMigrator.csproj")
    .WithReference(database)
    .WaitFor(database);

builder.AddDotnetProject("admin-api", "../MediaCore.Admin.Api/MediaCore.Admin.Api.csproj")
    .WithReference(database)
    .WithReference(kafka)
    .WithReference(analyticsDatabase)
    .WithReference(seq)
    .WithReference(databaseMigrator)
    .WaitFor(database)
    .WaitFor(kafka)
    .WaitFor(analyticsDatabase)
    .WaitFor(seq)
    .WaitForCompletion(databaseMigrator);

builder.AddDotnetProject("content-api", "../MediaCore.Content.Api/MediaCore.Content.Api.csproj")
    .WithReference(database)
    .WithReference(kafka)
    .WithReference(analyticsDatabase)
    .WithReference(seq)
    .WithReference(databaseMigrator)
    .WaitFor(database)
    .WaitFor(kafka)
    .WaitFor(analyticsDatabase)
    .WaitFor(seq)
    .WaitForCompletion(databaseMigrator);

builder.AddDotnetProject("worker", "../MediaCore.Worker/MediaCore.Worker.csproj")
    .WithReference(database)
    .WithReference(kafka)
    .WithReference(analyticsDatabase)
    .WithReference(seq)
    .WithReference(databaseMigrator)
    .WaitFor(database)
    .WaitFor(kafka)
    .WaitFor(analyticsDatabase)
    .WaitFor(seq)
    .WaitForCompletion(databaseMigrator);

await builder.Build().RunAsync().ConfigureAwait(false);
