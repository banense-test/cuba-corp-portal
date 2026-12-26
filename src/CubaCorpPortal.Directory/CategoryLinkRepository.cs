using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Directory;

/// <summary>The Npgsql repository over TBL-004 worker_category_link (two columns, CON-016).</summary>
public sealed class CategoryLinkRepository : ICategoryLinkStore
{
    private readonly IPortalSession _session;

    public CategoryLinkRepository(IPortalStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _session = store.Session;
    }

    public async Task<IReadOnlyDictionary<string, WorkerCategory>> SelectForAsync(
        IReadOnlyCollection<string> adUserIds,
        CancellationToken ct = default)
    {
        var result = new Dictionary<string, WorkerCategory>(StringComparer.Ordinal);
        if (adUserIds.Count == 0)
            return result;

        var rows = await _session.ReadAsync(
            "SELECT ad_user_id, category FROM worker_category_link WHERE ad_user_id = ANY(@ad_user_ids)",
            new Dictionary<string, object?> { ["@ad_user_ids"] = adUserIds.ToArray() },
            ct).ConfigureAwait(false);

        foreach (var row in rows)
        {
            var id = row.GetRequiredString("ad_user_id");
            var text = row.GetStringOrNull("category");
            if (WorkerCategoryText.TryParse(text, out var category))
                result[id] = category;
        }

        return result;
    }

    public Task UpsertAsync(string adUserId, WorkerCategory category, CancellationToken ct = default)
        => _session.ExecuteAsync(
            "INSERT INTO worker_category_link (ad_user_id, category) VALUES (@ad_user_id, @category) " +
            "ON CONFLICT (ad_user_id) DO UPDATE SET category = EXCLUDED.category",
            new Dictionary<string, object?>
            {
                ["@ad_user_id"] = adUserId,
                ["@category"] = WorkerCategoryText.ToText(category)
            },
            ct);

    public Task DeleteAsync(string adUserId, CancellationToken ct = default)
        => _session.ExecuteAsync(
            "DELETE FROM worker_category_link WHERE ad_user_id = @ad_user_id",
            new Dictionary<string, object?> { ["@ad_user_id"] = adUserId },
            ct);
}
