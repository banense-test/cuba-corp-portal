using CubaCorpPortal.Audit;

namespace CubaCorpPortal.Tests.Fakes;

public sealed class FakeAuditStore : IAuditStore
{
    private readonly List<AuditEntry> _inserted = new();

    public IReadOnlyList<AuditEntry> Inserted => _inserted;

    public Task<AuditEntry> InsertAsync(AuditEntry entry, CancellationToken ct = default)
    {
        _inserted.Add(entry);
        return Task.FromResult(entry);
    }
}
