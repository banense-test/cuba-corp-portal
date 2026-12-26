namespace CubaCorpPortal.Directory;

/// <summary>
/// The port with no configured directory connection. It answers exactly as an
/// unreachable Active Directory does - the caller states that the directory cannot be
/// read now (UC-010 A2). CON-002: no local copy exists to fall back on.
/// </summary>
public sealed class UnavailablePersonDirectory : IPersonDirectory
{
    public Task<IReadOnlyList<DirectoryEntry>> SearchAsync(string? term, string? department, string? office, CancellationToken ct = default)
        => throw new DirectoryUnavailableException("The Active Directory connection is not configured.");

    public Task<DirectoryEntry?> ReadAsync(string adUserId, CancellationToken ct = default)
        => throw new DirectoryUnavailableException("The Active Directory connection is not configured.");

    public Task<IReadOnlyDictionary<string, string>> ResolveNamesAsync(IReadOnlyCollection<string> adUserIds, CancellationToken ct = default)
        => throw new DirectoryUnavailableException("The Active Directory connection is not configured.");
}
