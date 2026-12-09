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

builder.AddDotnetProject("admin-api", "../MediaCore.Admin.Api/MediaCore.Admin.Api.csproj")
    .WithReference(database)
    .WithReference(kafka)
    .WithReference(analyticsDatabase)
    .WithReference(seq)
    .WaitFor(database)
    .WaitFor(kafka)
    .WaitFor(analyticsDatabase)
    .WaitFor(seq);

builder.AddDotnetProject("content-api", "../MediaCore.Content.Api/MediaCore.Content.Api.csproj")
    .WithReference(database)
    .WithReference(kafka)
    .WithReference(analyticsDatabase)
    .WithReference(seq)
    .WaitFor(database)
    .WaitFor(kafka)
    .WaitFor(analyticsDatabase)
    .WaitFor(seq);

builder.AddDotnetProject("worker", "../MediaCore.Worker/MediaCore.Worker.csproj")
    .WithReference(database)
    .WithReference(kafka)
    .WithReference(analyticsDatabase)
    .WithReference(seq)
    .WaitFor(database)
    .WaitFor(kafka)
    .WaitFor(analyticsDatabase)
    .WaitFor(seq);

await builder.Build().RunAsync().ConfigureAwait(false);
