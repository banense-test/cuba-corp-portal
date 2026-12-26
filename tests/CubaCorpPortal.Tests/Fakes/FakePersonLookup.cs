using CubaCorpPortal.Directory;

namespace CubaCorpPortal.Tests.Fakes;

/// <summary>A directory lookup with no network: the names the export resolves.</summary>
public sealed class FakePersonLookup : IPersonLookup
{
    public Dictionary<string, string> Names { get; } = new(StringComparer.Ordinal);

    public List<DirectoryEntry> Entries { get; } = new();

    public bool Unavailable { get; set; }

    public Task<IReadOnlyList<DirectoryEntry>> SearchAsync(
        string? term, string? department, string? office, WorkerCategory? category, CancellationToken ct = default)
    {
        if (Unavailable)
            throw new DirectoryUnavailableException("Active Directory could not be read (CON-002).");

        return Task.FromResult<IReadOnlyList<DirectoryEntry>>(Entries);
    }

    public Task<DirectoryEntry?> DetailAsync(string adUserId, CancellationToken ct = default)
        => Task.FromResult<DirectoryEntry?>(Entries.FirstOrDefault(e => e.AdUserId == adUserId));

    public Task<IReadOnlyDictionary<string, string>> ResolveNamesAsync(
        IReadOnlyCollection<string> adUserIds, CancellationToken ct = default)
    {
        if (Unavailable)
            throw new DirectoryUnavailableException("Active Directory could not be read (CON-002).");

        return Task.FromResult<IReadOnlyDictionary<string, string>>(
            Names.Where(pair => adUserIds.Contains(pair.Key))
                 .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal));
    }
}
