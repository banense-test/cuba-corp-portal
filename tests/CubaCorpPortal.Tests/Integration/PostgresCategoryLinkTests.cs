using CubaCorpPortal.Audit;
using CubaCorpPortal.Directory;
using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests.Integration;

/// <summary>
/// CategoryLinkRepository and its audited path against PostgreSQL 18 (Implementation Model#F2):
/// the ON CONFLICT (ad_user_id) upsert, the DELETE of a clear, the audit row in the same
/// transaction and the two-column shape of TBL-004 (CON-016, NFR-001, R005).
/// </summary>
public class PostgresCategoryLinkTests
{
    private static readonly FixedClock Clock = new(new DateTimeOffset(2026, 6, 22, 9, 0, 0, TimeSpan.Zero));

    private sealed record Wired(ICategoryLink Links, PortalDataStore Portal);

    private static Wired Build(string connectionString)
    {
        var portal = new PortalDataStore(connectionString);
        var repository = new CategoryLinkRepository(portal);
        var audit = new AuditedWriteService(new AuditStore(portal));
        return new Wired(new CategoryLinkStore(repository, audit, Clock, portal), portal);
    }

    private static async Task<long> ScalarAsync(PortalDataStore portal, string sql)
    {
        var rows = await portal.Session.ReadAsync(sql, new Dictionary<string, object?>());
        return Convert.ToInt64(rows[0].Values.First());
    }

    [Fact]
    public async Task An_assign_upserts_the_link_and_writes_its_audit_row()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        await w.Links.AssignAsync("a.ramirez", WorkerCategory.Contractor, "l.gomez");

        var read = await w.Links.ForUserIdsAsync(new[] { "a.ramirez" });
        Assert.Equal(WorkerCategory.Contractor, read["a.ramirez"]);
        Assert.Equal(1L, await ScalarAsync(w.Portal,
            "SELECT count(*) FROM worker_category_link WHERE ad_user_id = 'a.ramirez' AND category = 'Contractor'"));
        Assert.Equal(1L, await ScalarAsync(w.Portal,
            "SELECT count(*) FROM audit_record WHERE audited_type = 'Category' AND action = 'CategorySet' " +
            "AND audited_id = 'a.ramirez' AND actor_ad_user_id = 'l.gomez'"));
    }

    [Fact]
    public async Task A_re_assign_updates_the_one_row_the_employee_holds()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        await w.Links.AssignAsync("a.ramirez", WorkerCategory.FullTime, "l.gomez");
        await w.Links.AssignAsync("a.ramirez", WorkerCategory.Intern, "l.gomez");

        Assert.Equal(1L, await ScalarAsync(w.Portal, "SELECT count(*) FROM worker_category_link"));
        Assert.Equal(1L, await ScalarAsync(w.Portal,
            "SELECT count(*) FROM worker_category_link WHERE category = 'Intern'"));
        Assert.Equal(2L, await ScalarAsync(w.Portal,
            "SELECT count(*) FROM audit_record WHERE audited_type = 'Category' AND action = 'CategorySet'"));
    }

    [Fact]
    public async Task A_clear_deletes_the_link_and_writes_its_audit_row()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        await w.Links.AssignAsync("a.ramirez", WorkerCategory.Contractor, "l.gomez");
        await w.Links.ClearAsync("a.ramirez", "l.gomez");

        Assert.Equal(0L, await ScalarAsync(w.Portal, "SELECT count(*) FROM worker_category_link"));
        var read = await w.Links.ForUserIdsAsync(new[] { "a.ramirez" });
        Assert.False(read.ContainsKey("a.ramirez"));
        Assert.Equal(1L, await ScalarAsync(w.Portal,
            "SELECT count(*) FROM audit_record WHERE audited_type = 'Category' AND action = 'CategoryCleared' " +
            "AND audited_id = 'a.ramirez' AND actor_ad_user_id = 'l.gomez'"));
    }

    [Fact]
    public async Task The_link_holds_two_columns_and_nothing_else()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        Assert.Equal(2L, await ScalarAsync(w.Portal,
            "SELECT count(*) FROM information_schema.columns WHERE table_name = 'worker_category_link'"));
    }
}
