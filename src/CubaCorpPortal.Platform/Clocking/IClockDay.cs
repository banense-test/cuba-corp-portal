using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Clocking;

/// <summary>
/// INT-001 IClockDay (COMP-002). Status, press, correction and the employee's own month.
/// </summary>
public interface IClockDay
{
    /// <summary>Today's status for the employee, on the Europe/Madrid calendar date.</summary>
    Task<ClockingDayStatus> StatusTodayAsync(string adUserId, CancellationToken ct = default);

    /// <summary>The status of one named day - the HR day view (UC-004).</summary>
    Task<ClockingDayStatus> StatusAsync(string adUserId, DateOnly workDate, CancellationToken ct = default);

    /// <summary>
    /// One press. A repeat of the same pressId returns the stored record and creates none;
    /// a press on a complete day is refused (CON-006, R003).
    /// </summary>
    Task<ClockingDayStatus> PressAsync(string adUserId, Guid pressId, CancellationToken ct = default);

    /// <summary>
    /// HR corrects or inserts a clocking: one new record appended and one audit row in the
    /// same transaction, or neither (CON-010, NFR-001).
    /// </summary>
    Task<ClockingDayStatus> CorrectAsync(
        string adUserId,
        DateOnly workDate,
        CorrectedTimes times,
        string reason,
        string actorAdUserId,
        CancellationToken ct = default);

    /// <summary>One ClockingDay per date of the month that holds at least one clocking.</summary>
    Task<IReadOnlyList<ClockingDay>> OwnMonthAsync(string adUserId, YearMonth month, CancellationToken ct = default);
}

/// <summary>The values the screen renders from: the state, the pair and the corrected flag.</summary>
public sealed record ClockingDayStatus
{
    public required string AdUserId { get; init; }
    public required DateOnly WorkDate { get; init; }
    public required DayState State { get; init; }
    public DateTimeOffset? ClockInUtc { get; init; }
    public DateTimeOffset? ClockOutUtc { get; init; }
    public bool IsCorrected { get; init; }

    public static ClockingDayStatus From(ClockingDay day) => new()
    {
        AdUserId = day.AdUserId,
        WorkDate = day.WorkDate,
        State = day.State,
        ClockInUtc = day.Effective?.ClockInUtc,
        ClockOutUtc = day.Effective?.ClockOutUtc,
        IsCorrected = day.IsCorrected
    };
}

/// <summary>The times HR enters, in Europe/Madrid local time, on one work date.</summary>
public readonly record struct CorrectedTimes(TimeOnly ClockIn, TimeOnly? ClockOut);

/// <summary>A press on a day whose pair is already complete is refused (CON-006).</summary>
public sealed class ClockingDayCompleteException : Exception
{
    public ClockingDayCompleteException(string adUserId, DateOnly workDate)
        : base($"At most one clocking pair per employee per calendar date (CON-006) - {adUserId} on {workDate:yyyy-MM-dd} is complete.")
    {
    }
}

/// <summary>UC-004 A1: the free-text reason is required.</summary>
public sealed class ReasonRequiredException : Exception
{
    public ReasonRequiredException()
        : base("A correction or insertion carries a free-text reason (FR-009, NFR-001).")
    {
    }
}

/// <summary>UC-004 A2: the entered times break the shape of a day (CON-006).</summary>
public sealed class DayShapeInvalidException : Exception
{
    public DayShapeInvalidException(string message) : base(message)
    {
    }
}
