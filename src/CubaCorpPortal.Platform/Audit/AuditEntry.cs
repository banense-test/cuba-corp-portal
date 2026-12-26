namespace CubaCorpPortal.Audit;

/// <summary>NFR-001: the three kinds of audited subject.</summary>
public enum AuditedType
{
    News,
    Clocking,
    Category
}

/// <summary>NFR-001, TBL-002: the eight audited actions, each belonging to one audited type.</summary>
public enum AuditAction
{
    Publish,
    Edit,
    Unpublish,
    Feature,
    Correct,
    Insert,
    CategorySet,
    CategoryCleared
}

/// <summary>
/// CLS-034 AuditEntry - the append-only audit row of NFR-001. PreviousValue and Reason
/// are carried by a clocking correction or insertion only.
/// </summary>
public sealed record AuditEntry
{
    public Guid AuditId { get; init; } = Guid.NewGuid();

    public required AuditedType AuditedType { get; init; }

    /// <summary>A news id, a clocking id, or - for a category change - the AD user id.</summary>
    public required string AuditedId { get; init; }

    public required AuditAction Action { get; init; }

    public required string ActorAdUserId { get; init; }

    public required DateTimeOffset OccurredAtUtc { get; init; }

    public string? PreviousValue { get; init; }

    public string? Reason { get; init; }
}
