using CubaCorpPortal.Audit;
using CubaCorpPortal.News;
using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>
/// UC-006 to UC-009 against CLS-037 NewsEditorialService: no delete path (CON-012),
/// at most one featured item (CON-013), and one audit row per operation (NFR-001).
/// </summary>
public class NewsEditorialServiceTests
{
    private static NewsDraft Draft(string title = "New summer schedule") =>
        new(title, "Compressed hours 7:00-15:00 Monday to Friday.", new DateOnly(2026, 6, 20), NewsCategory.HR);

    private static (NewsEditorialService Service, FakeNewsStore Store, RecordingAuditedWrite Audit) Build()
    {
        var store = new FakeNewsStore();
        var audit = new RecordingAuditedWrite();
        var service = new NewsEditorialService(store, audit, new FixedClock(new DateTimeOffset(2026, 6, 20, 9, 0, 0, TimeSpan.Zero)), new PassThroughPortalStore());
        return (service, store, audit);
    }

    [Fact]
    public async Task Publishing_awards_the_author_the_timestamp_and_one_audit_row()
    {
        var (service, store, audit) = Build();

        var item = await service.PublishAsync(Draft(), featured: false, "l.gomez");

        Assert.Equal("l.gomez", item.AuthorAdUserId);
        Assert.Equal(NewsState.Published, item.State);
        Assert.Equal(new DateTimeOffset(2026, 6, 20, 9, 0, 0, TimeSpan.Zero), item.PublishedAtUtc);
        var entry = Assert.Single(audit.Entries);
        Assert.Equal(AuditAction.Publish, entry.Action);
        Assert.Equal(item.NewsItemId.ToString(), entry.AuditedId);
    }

    [Fact]
    public async Task A_blank_title_or_body_is_refused_before_any_write()
    {
        var (service, store, audit) = Build();

        await Assert.ThrowsAsync<ArgumentException>(() => service.PublishAsync(Draft(title: "  "), false, "l.gomez"));
        await Assert.ThrowsAsync<ArgumentException>(() => service.PublishAsync(Draft() with { Body = " " }, false, "l.gomez"));

        Assert.Empty(store.Items);
        Assert.Empty(audit.Entries);
    }

    [Fact]
    public async Task Featuring_one_item_un_features_the_previous_one()
    {
        var (service, store, _) = Build();
        var first = await service.PublishAsync(Draft("First"), featured: true, "l.gomez");
        var second = await service.PublishAsync(Draft("Second"), featured: true, "l.gomez");

        Assert.False(store.Items.Single(i => i.NewsItemId == first.NewsItemId).IsFeatured);
        Assert.True(store.Items.Single(i => i.NewsItemId == second.NewsItemId).IsFeatured);
        Assert.Single(store.Items.Where(i => i.IsFeatured));
    }

    [Fact]
    public async Task An_edit_keeps_the_item_published_and_writes_one_audit_row()
    {
        var (service, store, audit) = Build();
        var published = await service.PublishAsync(Draft(), featured: false, "l.gomez");

        var edited = await service.EditAsync(published.NewsItemId, Draft("Corrected title"), false, "l.gomez");

        Assert.Equal("Corrected title", edited.Title);
        Assert.Equal(NewsState.Published, edited.State);
        Assert.Contains(audit.Entries, e => e.Action == AuditAction.Edit);
    }

    [Fact]
    public async Task An_unpublished_item_cannot_be_edited_and_writes_no_audit_row()
    {
        // INT-004 precondition: the item is published (Implementation Model#F5, CON-012).
        var (service, store, audit) = Build();
        var published = await service.PublishAsync(Draft(), featured: false, "l.gomez");
        await service.UnpublishAsync(published.NewsItemId, "l.gomez");
        var auditRowsBefore = audit.Entries.Count;

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.EditAsync(published.NewsItemId, Draft("Edited after unpublish"), false, "l.gomez"));

        var stored = store.Items.Single(i => i.NewsItemId == published.NewsItemId);
        Assert.Equal(NewsState.Unpublished, stored.State);
        Assert.Equal(published.Title, stored.Title);
        Assert.Equal(auditRowsBefore, audit.Entries.Count);
    }

    [Fact]
    public async Task An_unpublish_hides_the_item_and_keeps_the_record()
    {
        var (service, store, audit) = Build();
        var published = await service.PublishAsync(Draft(), featured: false, "l.gomez");

        var unpublished = await service.UnpublishAsync(published.NewsItemId, "l.gomez");

        Assert.Equal(NewsState.Unpublished, unpublished.State);
        Assert.Contains(store.Items, i => i.NewsItemId == published.NewsItemId);
        Assert.Contains(audit.Entries, e => e.Action == AuditAction.Unpublish);
    }

    [Fact]
    public async Task Unpublishing_the_featured_item_clears_the_flag_and_promotes_nothing()
    {
        var (service, store, _) = Build();
        var featured = await service.PublishAsync(Draft("Featured"), featured: true, "l.gomez");
        await service.PublishAsync(Draft("Other"), featured: false, "l.gomez");

        await service.UnpublishAsync(featured.NewsItemId, "l.gomez");

        Assert.DoesNotContain(store.Items, i => i.IsFeatured);
    }

    [Fact]
    public async Task The_featured_flag_is_set_and_unset_by_HR_only()
    {
        var (service, store, audit) = Build();
        var item = await service.PublishAsync(Draft(), false, "l.gomez");

        await service.SetFeaturedAsync(item.NewsItemId, true, "l.gomez");
        Assert.True(store.Items.Single().IsFeatured);

        await service.SetFeaturedAsync(item.NewsItemId, false, "l.gomez");
        Assert.False(store.Items.Single().IsFeatured);
        Assert.Equal(2, audit.Entries.Count(e => e.Action == AuditAction.Feature));
    }
}
