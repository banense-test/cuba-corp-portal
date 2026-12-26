using CubaCorpPortal.Audit;
using CubaCorpPortal.Directory;
using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>
/// UC-011 against CLS-028 CategoryLinkStore: the only local write about a person, its
/// audit row in the same transaction (NFR-001, R005), and clearing leaving no row (CON-009).
/// </summary>
public class CategoryLinkStoreTests
{
    private sealed class InMemoryCategoryLinkStore : ICategoryLinkStore
    {
        public Dictionary<string, WorkerCategory> Rows { get; } = new(StringComparer.Ordinal);

        public Task<IReadOnlyDictionary<string, WorkerCategory>> SelectForAsync(IReadOnlyCollection<string> adUserIds, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyDictionary<string, WorkerCategory>>(
                Rows.Where(pair => adUserIds.Contains(pair.Key))
                    .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal));

        public Task UpsertAsync(string adUserId, WorkerCategory category, CancellationToken ct = default)
        {
            Rows[adUserId] = category;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(string adUserId, CancellationToken ct = default)
        {
            Rows.Remove(adUserId);
            return Task.CompletedTask;
        }
    }

    private static (CategoryLinkStore Service, InMemoryCategoryLinkStore Store, RecordingAuditedWrite Audit)
        Build()
    {
        var store = new InMemoryCategoryLinkStore();
        var audit = new RecordingAuditedWrite();
        var service = new CategoryLinkStore(store, audit, new FixedClock(new DateTimeOffset(2026, 6, 22, 8, 0, 0, TimeSpan.Zero)), new PassThroughPortalStore());
        return (service, store, audit);
    }

    [Fact]
    public async Task Assigning_writes_the_link_and_its_audit_row()
    {
        var (service, store, audit) = Build();

        await service.AssignAsync("m.torres", WorkerCategory.Intern, "l.gomez");

        Assert.Equal(WorkerCategory.Intern, store.Rows["m.torres"]);
        var entry = Assert.Single(audit.Entries);
        Assert.Equal(AuditedType.Category, entry.AuditedType);
        Assert.Equal(AuditAction.CategorySet, entry.Action);
        Assert.Equal("m.torres", entry.AuditedId);
        Assert.Equal("l.gomez", entry.ActorAdUserId);
        Assert.Null(entry.PreviousValue);
        Assert.Null(entry.Reason);
    }

    [Fact]
    public async Task Clearing_removes_the_row_and_writes_its_audit_row()
    {
        var (service, store, audit) = Build();
        await service.AssignAsync("m.torres", WorkerCategory.Intern, "l.gomez");

        await service.ClearAsync("m.torres", "l.gomez");

        Assert.False(store.Rows.ContainsKey("m.torres"));
        Assert.Contains(audit.Entries, e => e.Action == AuditAction.CategoryCleared);
    }

    [Fact]
    public async Task A_worker_with_no_link_is_absent_from_the_map_and_no_default_is_invented()
    {
        var (service, _, _) = Build();
        await service.AssignAsync("l.gomez", WorkerCategory.FullTime, "l.gomez");

        var map = await service.ForUserIdsAsync(new[] { "l.gomez", "m.torres" });

        Assert.Equal(WorkerCategory.FullTime, map["l.gomez"]);
        Assert.False(map.ContainsKey("m.torres"));
    }

    [Fact]
    public async Task A_blank_AD_user_id_is_refused_on_assign()
    {
        var (service, _, _) = Build();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AssignAsync("  ", WorkerCategory.Intern, "l.gomez"));
    }
}
