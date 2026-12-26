using CubaCorpPortal.Audit;

namespace CubaCorpPortal.Tests.Fakes;

/// <summary>Records the audit rows a path appends; can be set to fail like a store refusal.</summary>
public sealed class RecordingAuditedWrite : IAuditedWrite
{
    private readonly List<AuditEntry> _entries = new();

    public IReadOnlyList<AuditEntry> Entries => _entries;

    public bool Fail { get; set; }

    public Task<AuditEntry> AppendAsync(AuditEntry entry, CancellationToken ct = default)
    {
        if (Fail)
            throw new InvalidOperationException("the audit row could not be written");

        _entries.Add(entry);
        return Task.FromResult(entry);
    }
}
