using ClickHouse.Driver;

namespace MediaCore.DatabaseMigrator;

public sealed class ClickHouseSchemaInitializer(IClickHouseClient client)
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await client.ExecuteNonQueryAsync(
            """
            CREATE TABLE IF NOT EXISTS content_access_events
            (
                event_id UUID,
                occurred_at DateTime64(3, 'UTC'),
                user_id String,
                content_id String,
                content_type LowCardinality(String),
                source LowCardinality(String)
            )
            ENGINE = MergeTree
            PARTITION BY toYYYYMM(occurred_at)
            ORDER BY (occurred_at, content_type, content_id, user_id, event_id)
            """,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }
}
