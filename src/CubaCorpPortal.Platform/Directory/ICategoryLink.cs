namespace CubaCorpPortal.Directory;

/// <summary>
/// INT-006 ICategoryLink (COMP-005). The one local link about a person: AD user id to
/// worker category, two columns and nothing else (CON-016).
/// </summary>
public interface ICategoryLink
{
    /// <summary>The category per id in one store query; an id with no link is absent (CON-009).</summary>
    Task<IReadOnlyDictionary<string, WorkerCategory>> ForUserIdsAsync(
        IReadOnlyCollection<string> adUserIds,
        CancellationToken ct = default);

    Task AssignAsync(string adUserId, WorkerCategory category, string actorAdUserId, CancellationToken ct = default);

    Task ClearAsync(string adUserId, string actorAdUserId, CancellationToken ct = default);
}

/// <summary>The repository over TBL-004 worker_category_link.</summary>
public interface ICategoryLinkStore
{
    Task<IReadOnlyDictionary<string, WorkerCategory>> SelectForAsync(
        IReadOnlyCollection<string> adUserIds,
        CancellationToken ct = default);

    Task UpsertAsync(string adUserId, WorkerCategory category, CancellationToken ct = default);

    Task DeleteAsync(string adUserId, CancellationToken ct = default);
}
