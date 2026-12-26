using CubaCorpPortal.Audit;
using CubaCorpPortal.News;
using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Npgsql;
using Xunit;

namespace CubaCorpPortal.Tests.Integration;

/// <summary>
/// NewsStore and its editorial path against PostgreSQL 18 (Implementation Model#F2): the
/// INSERT, the UPDATE ... RETURNING of an edit and an unpublish, ClearFeaturedAsync and the
/// ux_news_featured unique index are the mechanisms (CON-012, CON-013, NFR-001).
/// </summary>
public class PostgresNewsStoreTests
{
    private static readonly FixedClock Clock = new(new DateTimeOffset(2026, 6, 20, 9, 0, 0, TimeSpan.Zero));

    private sealed record Wired(NewsStore Store, NewsEditorialService Editorial, PortalDataStore Portal);

    private static Wired Build(string connectionString)
    {
        var portal = new PortalDataStore(connectionString);
        var store = new NewsStore(portal);
        var audit = new AuditedWriteService(new AuditStore(portal));
        return new Wired(store, new NewsEditorialService(store, audit, Clock, portal), portal);
    }

    private static NewsDraft Draft(string title) =>
        new(title, "Compressed hours 7:00-15:00 Monday to Friday.", new DateOnly(2026, 6, 20), NewsCategory.HR);

    private static async Task<long> ScalarAsync(PortalDataStore portal, string sql)
    {
        var rows = await portal.Session.ReadAsync(sql, new Dictionary<string, object?>());
        return Convert.ToInt64(rows[0].Values.First());
    }

    [Fact]
    public async Task An_unpublish_hides_the_item_and_keeps_the_row()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        var item = await w.Editorial.PublishAsync(Draft("Summer schedule"), featured: false, "l.gomez");
        var unpublished = await w.Editorial.UnpublishAsync(item.NewsItemId, "l.gomez");

        Assert.Equal(NewsState.Unpublished, unpublished.State);
        Assert.False(unpublished.IsFeatured);
        Assert.Equal(1L, await ScalarAsync(w.Portal, "SELECT count(*) FROM news_item"));
        Assert.Equal(0L, await ScalarAsync(w.Portal, "SELECT count(*) FROM news_item WHERE state = 'Published'"));
        Assert.Equal(1L, await ScalarAsync(w.Portal,
            $"SELECT count(*) FROM audit_record WHERE audited_type = 'News' AND action = 'Unpublish' " +
            $"AND audited_id = '{item.NewsItemId}' AND actor_ad_user_id = 'l.gomez'"));
    }

    [Fact]
    public async Task An_edit_updates_the_published_item_and_writes_its_audit_row()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        var item = await w.Editorial.PublishAsync(Draft("Summer scheduel"), featured: false, "l.gomez");
        var edited = await w.Editorial.EditAsync(item.NewsItemId, Draft("Summer schedule"), featured: false, "l.gomez");

        Assert.Equal("Summer schedule", edited.Title);
        var stored = await w.Store.ReadPublishedAsync(item.NewsItemId);
        Assert.NotNull(stored);
        Assert.Equal("Summer schedule", stored!.Title);
        Assert.Equal(1L, await ScalarAsync(w.Portal, "SELECT count(*) FROM news_item"));
        Assert.Equal(1L, await ScalarAsync(w.Portal,
            $"SELECT count(*) FROM audit_record WHERE audited_type = 'News' AND action = 'Edit' AND audited_id = '{item.NewsItemId}'"));
    }

    [Fact]
    public async Task Featuring_one_item_un_features_the_previous_one()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        var first = await w.Editorial.PublishAsync(Draft("First"), featured: true, "l.gomez");
        var second = await w.Editorial.PublishAsync(Draft("Second"), featured: true, "l.gomez");

        Assert.Equal(1L, await ScalarAsync(w.Portal, "SELECT count(*) FROM news_item WHERE is_featured = true"));
        var featured = await w.Store.FeaturedAsync();
        Assert.NotNull(featured);
        Assert.Equal(second.NewsItemId, featured!.NewsItemId);
        Assert.False((await w.Store.ReadAsync(first.NewsItemId))!.IsFeatured);
    }

    [Fact]
    public async Task ux_news_featured_refuses_a_second_featured_row_at_the_store()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        var first = await w.Editorial.PublishAsync(Draft("First"), featured: true, "l.gomez");
        var second = await w.Editorial.PublishAsync(Draft("Second"), featured: false, "l.gomez");

        var ex = await Assert.ThrowsAsync<PostgresException>(() =>
            w.Portal.InTransactionAsync((_, ct) => w.Store.UpdateAsync(second with { IsFeatured = true }, ct)));

        Assert.Equal(PostgresErrorCodes.UniqueViolation, ex.SqlState);
        Assert.Equal(1L, await ScalarAsync(w.Portal, "SELECT count(*) FROM news_item WHERE is_featured = true"));
        Assert.Equal(first.NewsItemId, (await w.Store.FeaturedAsync())!.NewsItemId);
    }

    [Fact]
    public async Task ClearFeaturedAsync_clears_the_flag_and_FeaturedAsync_returns_null()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        await w.Editorial.PublishAsync(Draft("First"), featured: true, "l.gomez");
        await w.Portal.InTransactionAsync(async (_, ct) =>
        {
            await w.Store.ClearFeaturedAsync(ct);
            return true;
        });

        Assert.Equal(0L, await ScalarAsync(w.Portal, "SELECT count(*) FROM news_item WHERE is_featured = true"));
        Assert.Null(await w.Store.FeaturedAsync());
    }

    [Fact]
    public async Task The_published_feed_is_newest_first_and_filters_by_category()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        await w.Editorial.PublishAsync(
            new NewsDraft("IT migration", "Body one", new DateOnly(2026, 6, 18), NewsCategory.IT), false, "l.gomez");
        await w.Editorial.PublishAsync(
            new NewsDraft("Open house", "Body two", new DateOnly(2026, 6, 15), NewsCategory.Events), false, "l.gomez");

        var all = await w.Store.ListPublishedAsync(null);
        Assert.Equal(new[] { "IT migration", "Open house" }, all.Select(i => i.Title).ToArray());

        var it = await w.Store.ListPublishedAsync(NewsCategory.IT);
        Assert.Equal("IT migration", Assert.Single(it).Title);
    }
}
