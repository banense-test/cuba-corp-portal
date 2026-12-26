using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Clocking;

/// <summary>
/// CLS-020 ClockingDay - the appended records of one employee on one Europe/Madrid
/// calendar date, and the day state derived from them (CON-006, CON-010).
/// The effective record is the last appended one; the earlier rows stand.
/// </summary>
public sealed class ClockingDay
{
    private readonly List<ClockingRecord> _records = new();

    public ClockingDay(string adUserId, DateOnly workDate)
    {
        AdUserId = adUserId;
        WorkDate = workDate;
    }

    public string AdUserId { get; }

    public DateOnly WorkDate { get; }

    public IReadOnlyList<ClockingRecord> Records => _records;

    /// <summary>Derived: None (no record), Open (no clock-out), Complete (a pair).</summary>
    public DayState State => Effective is null
        ? DayState.None
        : Effective.ClockOutUtc is null ? DayState.Open : DayState.Complete;

    public bool IsOpen => State == DayState.Open;

    public bool IsComplete => State == DayState.Complete;

    /// <summary>FR-005: a day HR corrected or inserted a clocking of.</summary>
    public bool IsCorrected => _records.Any(r => r.Source != ClockingSource.Employee);

    /// <summary>The last appended record - the one that stands for the day.</summary>
    public ClockingRecord? Effective
        => _records.Count == 0 ? null : _records.OrderBy(r => r.AppendSeq).Last();

    public bool HoldsPress(Guid pressId) => _records.Any(r => r.PressId == pressId);

    public void Append(ClockingRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        _records.Add(record);
    }
}
