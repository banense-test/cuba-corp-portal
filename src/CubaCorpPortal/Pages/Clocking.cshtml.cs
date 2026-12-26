using CubaCorpPortal.Clocking;
using CubaCorpPortal.Platform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CubaCorpPortal.Pages;

/// <summary>
/// CLS-002 ClockingHistoryPage - UC-002. The employee's own current month, and the HR-only
/// [Export CSV (HR)] control that re-enters UC-003's export for the month the card names.
/// No correction control renders on any row (FR-009).
/// </summary>
public class ClockingModel : PageModel
{
    private readonly ISessionIdentity _session;
    private readonly IClockDay _clockDay;
    private readonly IMonthReport _monthReport;
    private readonly ICorporateClock _clock;

    public ClockingModel(
        ISessionIdentity session,
        IClockDay clockDay,
        IMonthReport monthReport,
        ICorporateClock clock)
    {
        _session = session;
        _clockDay = clockDay;
        _monthReport = monthReport;
        _clock = clock;
    }

    public sealed record HistoryRow(string Date, string ClockIn, string ClockOut, string Hours, string Status);

    public string MonthLabel { get; private set; } = string.Empty;

    public bool IsHr { get; private set; }

    public bool Unreadable { get; private set; }

    public IReadOnlyList<HistoryRow> Rows { get; private set; } = Array.Empty<HistoryRow>();

    private YearMonth CurrentMonth() => YearMonth.Of(_clock.TodayInMadrid());

    public async Task OnGetAsync(CancellationToken ct)
    {
        var actor = _session.Current();
        IsHr = actor.IsHr;

        var month = CurrentMonth();
        MonthLabel = month.FirstDay.ToString("MMMM yyyy");

        try
        {
            var days = await _clockDay.OwnMonthAsync(actor.AdUserId, month, ct);
            Rows = days.Select(ToRow).ToList();
        }
        catch (Exception)
        {
            Unreadable = true;
        }
    }

    public async Task<IActionResult> OnGetExportAsync(CancellationToken ct)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            return Forbid();

        var csv = await _monthReport.ExportCsvAsync(CurrentMonth(), ct);
        return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", "clocking-report.csv");
    }

    private HistoryRow ToRow(ClockingDay day)
    {
        var effective = day.Effective;
        if (effective is null)
            return new HistoryRow(day.WorkDate.ToString("ddd MMM d"), "", "", "", "None");

        var clockIn = _clock.ToLocal(effective.ClockInUtc).ToString("HH:mm");
        var clockOut = effective.ClockOutUtc is null
            ? "\u2014"
            : _clock.ToLocal(effective.ClockOutUtc.Value).ToString("HH:mm");

        var hours = "\u2014";
        if (effective.ClockOutUtc is not null)
        {
            var span = effective.ClockOutUtc.Value - effective.ClockInUtc;
            var totalMinutes = (int)Math.Round(span.TotalMinutes);
            hours = $"{totalMinutes / 60}h {totalMinutes % 60:00}m";
        }

        var status = day.State == DayState.Open ? "In progress" : "Complete";
        return new HistoryRow(day.WorkDate.ToString("ddd MMM d"), clockIn, clockOut, hours, status);
    }
}
