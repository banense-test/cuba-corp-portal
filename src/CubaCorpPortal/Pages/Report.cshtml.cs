using System.Globalization;
using CubaCorpPortal.Clocking;
using CubaCorpPortal.Directory;
using CubaCorpPortal.Platform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CubaCorpPortal.Pages;

/// <summary>
/// CLS-006 ClockingReportPage - UC-003 (the month table and the FR-005 export) and the HR
/// only correction panel CLS-008 DayCorrectionPanel for UC-004.
/// </summary>
public class ReportModel : PageModel
{
    private readonly ISessionIdentity _session;
    private readonly IMonthReport _monthReport;
    private readonly IClockDay _clockDay;
    private readonly ICorporateClock _clock;

    public ReportModel(
        ISessionIdentity session,
        IMonthReport monthReport,
        IClockDay clockDay,
        ICorporateClock clock)
    {
        _session = session;
        _monthReport = monthReport;
        _clockDay = clockDay;
        _clock = clock;
    }

    public YearMonth Month { get; private set; }

    public string MonthLabel { get; private set; } = string.Empty;

    public bool Unreadable { get; private set; }

    public IReadOnlyList<ReportRow> Rows { get; private set; } = Array.Empty<ReportRow>();

    [BindProperty]
    public string AdUserId { get; set; } = string.Empty;

    [BindProperty]
    public DateOnly WorkDate { get; set; }

    [BindProperty]
    public TimeOnly ClockIn { get; set; }

    [BindProperty]
    public TimeOnly? ClockOut { get; set; }

    [BindProperty]
    public string Reason { get; set; } = string.Empty;

    [TempData]
    public string? Message { get; set; }

    public string Dash(string value) => string.IsNullOrEmpty(value) ? "\u2014" : value;

    public string ScreenHoursOrDash(string hoursWorked)
    {
        if (string.IsNullOrEmpty(hoursWorked))
            return "\u2014";

        if (!double.TryParse(hoursWorked, NumberStyles.Float, CultureInfo.InvariantCulture, out var hours))
            return "\u2014";

        var totalMinutes = (int)Math.Round(hours * 60);
        return $"{totalMinutes / 60}h {totalMinutes % 60:00}m";
    }

    public async Task<IActionResult> OnGetAsync(int? year, int? month, CancellationToken ct)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            return Forbid();

        var today = _clock.TodayInMadrid();
        var selected = year is >= 2000 and <= 9999 && month is >= 1 and <= 12
            ? new YearMonth(year!.Value, month!.Value)
            : YearMonth.Of(today);

        Month = selected;
        MonthLabel = selected.FirstDay.ToString("MMMM yyyy");
        WorkDate = today;

        try
        {
            var report = await _monthReport.MonthAsync(selected, ct);
            Rows = report.Rows;
        }
        catch (Exception)
        {
            Unreadable = true;
        }

        return Page();
    }

    public async Task<IActionResult> OnGetExportAsync(int year, int month, CancellationToken ct)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            return Forbid();

        try
        {
            var csv = await _monthReport.ExportCsvAsync(new YearMonth(year, month), ct);
            return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", $"clocking-report-{year:D4}-{month:D2}.csv");
        }
        catch (DirectoryUnavailableException)
        {
            Message = "The export could not be produced: Active Directory cannot be read now (CON-002).";
            return RedirectToPage();
        }
    }

    public async Task<IActionResult> OnPostCorrectAsync(CancellationToken ct)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            return Forbid();

        try
        {
            await _clockDay.CorrectAsync(
                AdUserId, WorkDate, new CorrectedTimes(ClockIn, ClockOut), Reason ?? string.Empty, actor.AdUserId, ct);
            Message = null;
        }
        catch (ReasonRequiredException ex)
        {
            Message = ex.Message;
        }
        catch (DayShapeInvalidException ex)
        {
            Message = ex.Message;
        }

        return RedirectToPage(new { year = WorkDate.Year, month = WorkDate.Month });
    }
}
