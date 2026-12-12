using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sqlserver")
    .WithLifetime(ContainerLifetime.Persistent);
var contentDatabase = sqlServer.AddDatabase("contentdb", "mediacore_content");
var managementDatabase = sqlServer.AddDatabase("managementdb", "mediacore_management");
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
    .WithReference(contentDatabase)
    .WithReference(managementDatabase)
    .WithReference(analyticsDatabase)
    .WaitFor(contentDatabase)
    .WaitFor(managementDatabase)
    .WaitFor(analyticsDatabase);

builder.AddDotnetProject("admin-api", "../MediaCore.Admin.Api/MediaCore.Admin.Api.csproj")
    .WithReference(contentDatabase)
    .WithReference(managementDatabase)
    .WithReference(kafka)
    .WithReference(analyticsDatabase)
    .WithReference(seq)
    .WithReference(databaseMigrator)
    .WaitFor(contentDatabase)
    .WaitFor(managementDatabase)
    .WaitFor(kafka)
    .WaitFor(analyticsDatabase)
    .WaitFor(seq)
    .WaitForCompletion(databaseMigrator);

builder.AddDotnetProject("content-api", "../MediaCore.Content.Api/MediaCore.Content.Api.csproj")
    .WithReference(contentDatabase)
    .WithReference(managementDatabase)
    .WithReference(kafka)
    .WithReference(analyticsDatabase)
    .WithReference(seq)
    .WithReference(databaseMigrator)
    .WaitFor(contentDatabase)
    .WaitFor(managementDatabase)
    .WaitFor(kafka)
    .WaitFor(analyticsDatabase)
    .WaitFor(seq)
    .WaitForCompletion(databaseMigrator);

builder.AddDotnetProject("worker", "../MediaCore.Worker/MediaCore.Worker.csproj")
    .WithReference(contentDatabase)
    .WithReference(managementDatabase)
    .WithReference(kafka)
    .WithReference(analyticsDatabase)
    .WithReference(seq)
    .WithReference(databaseMigrator)
    .WaitFor(contentDatabase)
    .WaitFor(managementDatabase)
    .WaitFor(kafka)
    .WaitFor(analyticsDatabase)
    .WaitFor(seq)
    .WaitForCompletion(databaseMigrator);

await builder.Build().RunAsync().ConfigureAwait(false);
