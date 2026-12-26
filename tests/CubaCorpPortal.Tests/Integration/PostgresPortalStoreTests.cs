using CubaCorpPortal.Platform;
using Xunit;

namespace CubaCorpPortal.Tests.Integration;

/// <summary>
/// INT-009 against PostgreSQL 18: one unit of work per audited write, and a write is refused
/// outside a transaction (R005, NFR-001).
/// </summary>
public class PostgresPortalStoreTests
{
    [Fact]
    public async Task A_write_outside_a_transaction_is_refused()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var portal = new PortalDataStore(connectionString);

        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await portal.Session.ExecuteAsync(
                "DELETE FROM news_item WHERE false",
                new Dictionary<string, object?>()));
    }

    [Fact]
    public async Task A_read_outside_a_transaction_runs_on_its_own()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var portal = new PortalDataStore(connectionString);

        var rows = await portal.Session.ReadAsync(
            "SELECT count(*) AS n FROM clocking_record",
            new Dictionary<string, object?>());

        Assert.Equal(0L, Convert.ToInt64(rows[0]["n"]));
    }
}
