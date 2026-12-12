using System.Reflection;

using ClickHouse.Driver;

using MediaCore.DatabaseMigrator;

namespace MediaCore.IntegrationTests;

public sealed class ClickHouseSchemaInitializerTests
{
    [Fact]
    public async Task InitializeExecutesSchemaAndPropagatesFailures()
    {
        var client = DispatchProxy.Create<IClickHouseClient, RecordingClient>();
        var recordingClient = (RecordingClient)client;
        using var cancellation = new CancellationTokenSource();
        var initializer = new ClickHouseSchemaInitializer(client);

        await initializer.InitializeAsync(cancellation.Token).ConfigureAwait(true);

        Assert.Equal(cancellation.Token, recordingClient.CancellationToken);
        Assert.Contains("CREATE TABLE IF NOT EXISTS content_access_events", recordingClient.Sql, StringComparison.Ordinal);
        Assert.Contains("occurred_at DateTime64(3, 'UTC')", recordingClient.Sql, StringComparison.Ordinal);
        Assert.Contains("PARTITION BY toYYYYMM(occurred_at)", recordingClient.Sql, StringComparison.Ordinal);
        Assert.Contains("ORDER BY (occurred_at, content_type, content_id, user_id, event_id)", recordingClient.Sql, StringComparison.Ordinal);

        recordingClient.Fail = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            initializer.InitializeAsync(cancellation.Token)).ConfigureAwait(true);
    }

    public class RecordingClient : DispatchProxy
    {
        public string Sql { get; private set; } = string.Empty;
        public CancellationToken CancellationToken { get; private set; }
        public bool Fail { get; set; }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            if (!string.Equals(targetMethod?.Name, nameof(IClickHouseClient.ExecuteNonQueryAsync), StringComparison.Ordinal) || args is null)
            {
                throw new InvalidOperationException("Unexpected ClickHouse client call.");
            }

            Sql = (string)args[0]!;
            CancellationToken = (CancellationToken)args[^1]!;
            return Fail
                ? Task.FromException<int>(new InvalidOperationException("ClickHouse failed."))
                : Task.FromResult(0);
        }
    }
}
