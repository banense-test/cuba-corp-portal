namespace CubaCorpPortal.Directory;

/// <summary>
/// CLS-026 DirectoryQueryService. Criteria become one live read of Active Directory;
/// the category is joined from the one local link in one store query and filtered on
/// - it narrows the result and decides no access (CON-014).
/// </summary>
public sealed class DirectoryQueryService : IPersonLookup
{
    private readonly IPersonDirectory _directory;
    private readonly ICategoryLink _categories;

    public DirectoryQueryService(IPersonDirectory directory, ICategoryLink categories)
    {
        _directory = directory;
        _categories = categories;
    }

    public async Task<IReadOnlyList<DirectoryEntry>> SearchAsync(
        string? term,
        string? department,
        string? office,
        WorkerCategory? category,
        CancellationToken ct = default)
    {
        var entries = await _directory.SearchAsync(term, department, office, ct).ConfigureAwait(false);
        var joined = await JoinAsync(entries, ct).ConfigureAwait(false);

        return category is null
            ? joined
            : joined.Where(entry => entry.Category == category).ToList();
    }

    public async Task<DirectoryEntry?> DetailAsync(string adUserId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(adUserId))
            return null;

        var entry = await _directory.ReadAsync(adUserId, ct).ConfigureAwait(false);
        if (entry is null)
            return null;

        var categories = await _categories.ForUserIdsAsync(new[] { adUserId }, ct).ConfigureAwait(false);
        return entry with { Category = categories.TryGetValue(adUserId, out var value) ? value : null };
    }

    public Task<IReadOnlyDictionary<string, string>> ResolveNamesAsync(
        IReadOnlyCollection<string> adUserIds,
        CancellationToken ct = default)
        => _directory.ResolveNamesAsync(adUserIds, ct);

    private async Task<List<DirectoryEntry>> JoinAsync(IReadOnlyList<DirectoryEntry> entries, CancellationToken ct)
    {
        if (entries.Count == 0)
            return new List<DirectoryEntry>();

        var ids = entries.Select(e => e.AdUserId).Distinct(StringComparer.Ordinal).ToList();
        var categories = await _categories.ForUserIdsAsync(ids, ct).ConfigureAwait(false);

        return entries
            .Select(entry => entry with
            {
                Category = categories.TryGetValue(entry.AdUserId, out var value) ? value : null
            })
            .ToList();
    }
}
