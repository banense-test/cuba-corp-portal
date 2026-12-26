namespace CubaCorpPortal.Audit;

/// <summary>
/// INT-007 IAuditedWrite (COMP-006). The only way an audit row is written (NFR-001).
/// It runs inside the caller's open IPortalStore transaction, so the audited write and
/// its audit row commit or neither does (R005).
/// </summary>
public interface IAuditedWrite
{
    /// <summary>
    /// Appends one audit row in the caller's open transaction. Precondition: the caller
    /// holds an open transaction; a call outside one is refused.
    /// </summary>
    Task<AuditEntry> AppendAsync(AuditEntry entry, CancellationToken ct = default);
}
