namespace CubaCorpPortal.Audit;

/// <summary>The repository behind CLS-035: insert only, never read by the portal (NFR-001).</summary>
public interface IAuditStore
{
    Task<AuditEntry> InsertAsync(AuditEntry entry, CancellationToken ct = default);
}
