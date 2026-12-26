using CubaCorpPortal.Clocking;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Controllers;

/// <summary>
/// CLS-013 ClockingHistoryController - UC-002 for the employee's own current month, and the
/// HR-only [Export CSV (HR)] control of SCR-02, which re-enters UC-003's export for the month
/// the card names (FR-004, FR-005).
/// </summary>
public sealed class ClockingHistoryController
{
    private readonly ISessionIdentity _session;
    private readonly IClockDay _clockDay;
    private readonly IMonthReport _monthReport;
    private readonly ICorporateClock _clock;

    public ClockingHistoryController(
        ISessionIdentity session,
        IClockDay clockDay,
        IMonthReport monthReport,
        ICorporateClock clock)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(clockDay);
        ArgumentNullException.ThrowIfNull(monthReport);
        ArgumentNullException.ThrowIfNull(clock);
        _session = session;
        _clockDay = clockDay;
        _monthReport = monthReport;
        _clock = clock;
    }

    /// <summary>
    /// The employee's own clockings for the current Europe/Madrid month, one day per date
    /// that holds at least one clocking, newest date first. No month other than the current
    /// one is offered and no other employee's rows can be reached (FR-004, CON-004).
    /// </summary>
    public Task<IReadOnlyList<ClockingDay>> OwnMonthAsync(CancellationToken ct = default)
        => _clockDay.OwnMonthAsync(_session.Current().AdUserId, CurrentMonth(), ct);

    /// <summary>
    /// The FR-005 export reached from the clocking-history card header. HR only (CON-011);
    /// the month exported is the month the card names.
    /// </summary>
    public Task<string> ExportCsvAsync(CancellationToken ct = default)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            throw new HrRequiredException("The clocking report export");

        return _monthReport.ExportCsvAsync(CurrentMonth(), ct);
    }

    private YearMonth CurrentMonth() => YearMonth.Of(_clock.TodayInMadrid());
}
