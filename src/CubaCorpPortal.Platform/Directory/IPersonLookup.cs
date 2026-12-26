namespace CubaCorpPortal.Directory;

/// <summary>
/// INT-005 IPersonLookup (COMP-005). One live read-only LDAP query per search, filtered
/// server-side, projected to the six identity attributes and paged; no local copy, no
/// cache (CON-002). The category filter narrows the result and decides no access (CON-014).
/// </summary>
public interface IPersonLookup
{
    Task<IReadOnlyList<DirectoryEntry>> SearchAsync(
        string? term,
        string? department,
        string? office,
        WorkerCategory? category,
        CancellationToken ct = default);

    Task<DirectoryEntry?> DetailAsync(string adUserId, CancellationToken ct = default);

    /// <summary>The name of each id in one LDAP query, for the export (NFR-002).</summary>
    Task<IReadOnlyDictionary<string, string>> ResolveNamesAsync(
        IReadOnlyCollection<string> adUserIds,
        CancellationToken ct = default);
}

/// <summary>
/// The port behind CLS-026 over the external directory. It exposes reads only: no write
/// operation exists on it (CON-002).
/// </summary>
public interface IPersonDirectory
{
    Task<IReadOnlyList<DirectoryEntry>> SearchAsync(
        string? term,
        string? department,
        string? office,
        CancellationToken ct = default);

    Task<DirectoryEntry?> ReadAsync(string adUserId, CancellationToken ct = default);

    Task<IReadOnlyDictionary<string, string>> ResolveNamesAsync(
        IReadOnlyCollection<string> adUserIds,
        CancellationToken ct = default);
}
