using CubaCorpPortal.Clocking;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Controllers;

/// <summary>
/// CLS-017 ClockingReportController - UC-003 (the month table and the FR-005 CSV export) and
/// UC-004 (HR corrects or inserts a clocking of a day). Both are HR actions (CON-011); the
/// day shape and the reason are IClockDay's rules, not the controller's.
/// </summary>
public sealed class ClockingReportController
{
    private readonly ISessionIdentity _session;
    private readonly IMonthReport _monthReport;
    private readonly IClockDay _clockDay;

    public ClockingReportController(
        ISessionIdentity session,
        IMonthReport monthReport,
        IClockDay clockDay)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(monthReport);
        ArgumentNullException.ThrowIfNull(clockDay);
        _session = session;
        _monthReport = monthReport;
        _clockDay = clockDay;
    }

    /// <summary>All employees' clockings of the month, one row per employee per day (FR-005).</summary>
    public Task<MonthReport> MonthAsync(YearMonth month, CancellationToken ct = default)
    {
        RequireHr("The clocking report");
        return _monthReport.MonthAsync(month, ct);
    }

    /// <summary>
    /// The FR-005 CSV: the eight columns in order, the Europe/Madrid month boundary, empty
    /// and never zero for a missing clock-out. An unreachable directory refuses the export -
    /// no local copy exists to fall back on (CON-002, UC-003 A3).
    /// </summary>
    public Task<string> ExportCsvAsync(YearMonth month, CancellationToken ct = default)
    {
        RequireHr("The clocking report export");
        return _monthReport.ExportCsvAsync(month, ct);
    }

    /// <summary>
    /// UC-004: HR corrects or inserts a clocking. The original record is never overwritten and
    /// never deleted - the correction appends, and its audit row is written in the same
    /// transaction (CON-010, NFR-001).
    /// </summary>
    public Task<ClockingDayStatus> CorrectAsync(
        string adUserId,
        DateOnly workDate,
        CorrectedTimes times,
        string reason,
        CancellationToken ct = default)
    {
        var actor = RequireHr("Correcting or inserting a clocking");
        return _clockDay.CorrectAsync(adUserId, workDate, times, reason, actor.AdUserId, ct);
    }

    private SessionIdentity RequireHr(string action)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            throw new HrRequiredException(action);

        return actor;
    }
}
