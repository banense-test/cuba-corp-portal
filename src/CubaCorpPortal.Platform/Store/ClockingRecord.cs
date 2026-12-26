namespace CubaCorpPortal.Platform;

/// <summary>
/// CLS-021 ClockingRecord - one appended clocking record (TBL-001).
/// CON-010: there is no update and no delete operation on this type. An HR correction
/// or insertion APPENDS a record; the earlier rows stand.
/// </summary>
public sealed record ClockingRecord
{
    public required Guid ClockingId { get; init; }

    /// <summary>Store-only append order: the effective record of a day is the greatest one.</summary>
    public long AppendSeq { get; init; }

    public required string AdUserId { get; init; }

    /// <summary>The Europe/Madrid calendar date the pair belongs to (CON-006, CON-004).</summary>
    public required DateOnly WorkDate { get; init; }

    /// <summary>The press key of an employee press; null on an HR-appended record (R003).</summary>
    public Guid? PressId { get; init; }

    public required DateTimeOffset ClockInUtc { get; init; }

    /// <summary>Null means the clock-out is missing - which FR-005 exports EMPTY, never zero.</summary>
    public DateTimeOffset? ClockOutUtc { get; init; }

    public required ClockingSource Source { get; init; }

    public required string RecordedBy { get; init; }

    public required DateTimeOffset RecordedAtUtc { get; init; }

    /// <summary>NFR-001: a clocking correction only.</summary>
    public string? PreviousValue { get; init; }

    /// <summary>NFR-001: a clocking correction only, free text.</summary>
    public string? Reason { get; init; }
}
