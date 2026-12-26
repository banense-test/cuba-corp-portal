namespace CubaCorpPortal.Audit;

/// <summary>
/// CLS-035 AuditedWriteService. The single append path for audit rows - a gateway, not
/// a decorator, not a trigger, not a queue (ADR: one audited-write mechanism).
/// </summary>
public sealed class AuditedWriteService : IAuditedWrite
{
    private readonly IAuditStore _store;

    public AuditedWriteService(IAuditStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _store = store;
    }

    public Task<AuditEntry> AppendAsync(AuditEntry entry, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(entry);
        Validate(entry);

        // The store refuses the insert when no transaction is open on the caller's behalf,
        // so an audited write cannot land without its audit row (R005).
        return _store.InsertAsync(entry, ct);
    }

    private static void Validate(AuditEntry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.ActorAdUserId))
            throw new ArgumentException("NFR-001: every audit row names the actor.", nameof(entry));

        var actionAllowed = entry.AuditedType switch
        {
            AuditedType.News => entry.Action is AuditAction.Publish or AuditAction.Edit or AuditAction.Unpublish or AuditAction.Feature,
            AuditedType.Clocking => entry.Action is AuditAction.Correct or AuditAction.Insert,
            AuditedType.Category => entry.Action is AuditAction.CategorySet or AuditAction.CategoryCleared,
            _ => false
        };

        if (!actionAllowed)
            throw new ArgumentException(
                $"NFR-001: action '{entry.Action}' does not belong to audited type '{entry.AuditedType}'.",
                nameof(entry));

        // NFR-001: only a clocking correction or insertion carries a previous value and a reason.
        if (entry.AuditedType != AuditedType.Clocking && (entry.PreviousValue is not null || entry.Reason is not null))
            throw new ArgumentException(
                "NFR-001: only a clocking correction keeps a previous value and a free-text reason.", nameof(entry));

        if (entry.AuditedType == AuditedType.Clocking && string.IsNullOrWhiteSpace(entry.Reason))
            throw new ArgumentException("NFR-001, FR-009: a clocking correction carries a free-text reason.", nameof(entry));
    }
}
