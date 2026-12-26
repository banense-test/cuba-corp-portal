using CubaCorpPortal.Clocking;
using CubaCorpPortal.News;
using CubaCorpPortal.Platform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CubaCorpPortal.Pages;

/// <summary>
/// CLS-001 HomePage - UC-001 (the clocking card) and the featured banner of UC-005. The
/// button state is read from the recorded day, never from the browser's clock (FR-007).
/// </summary>
public class IndexModel : PageModel
{
    private readonly ISessionIdentity _session;
    private readonly IClockDay _clockDay;
    private readonly INewsFeed _feed;
    private readonly ICorporateClock _clock;

    public IndexModel(ISessionIdentity session, IClockDay clockDay, INewsFeed feed, ICorporateClock clock)
    {
        _session = session;
        _clockDay = clockDay;
        _feed = feed;
        _clock = clock;
    }

    public string ActorName { get; private set; } = string.Empty;

    public string TodayLine { get; private set; } = string.Empty;

    public ClockingDayStatus? Status { get; private set; }

    public NewsItem? Featured { get; private set; }

    public string ClockInText { get; private set; } = string.Empty;

    public string StateText { get; private set; } = string.Empty;

    [TempData]
    public string? Message { get; set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        var actor = _session.Current();
        ActorName = actor.SamAccountName;

        var today = _clock.TodayInMadrid();
        TodayLine = $"{today:dddd, MMMM d} - Corporate network";

        Status = await _clockDay.StatusTodayAsync(actor.AdUserId, ct);
        StateText = Status.State switch
        {
            DayState.Open => "Present",
            DayState.Complete => "Complete",
            _ => string.Empty
        };

        if (Status.ClockInUtc is not null)
            ClockInText = _clock.ToLocal(Status.ClockInUtc.Value).ToString("HH:mm");

        Featured = await _feed.FeaturedAsync(ct);
    }

    public async Task<IActionResult> OnPostPressAsync(CancellationToken ct)
    {
        var actor = _session.Current();

        try
        {
            await _clockDay.PressAsync(actor.AdUserId, Guid.NewGuid(), ct);
            Message = null;
        }
        catch (ClockingDayCompleteException)
        {
            Message = "The pair for today is already complete: a press is not accepted (CON-006).";
        }

        return RedirectToPage();
    }
}
