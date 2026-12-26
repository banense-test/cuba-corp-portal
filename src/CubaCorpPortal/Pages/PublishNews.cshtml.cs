using System.ComponentModel.DataAnnotations;
using CubaCorpPortal.News;
using CubaCorpPortal.Platform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CubaCorpPortal.Pages;

/// <summary>
/// CLS-005 PublishNewsPage - UC-006, and the edit form of CLS-010 EditNewsForm for UC-007.
/// The featured flag is set by HR and never by a rule (CON-013, FR-010).
/// </summary>
public class PublishNewsModel : PageModel
{
    private readonly ISessionIdentity _session;
    private readonly INewsEditorial _editorial;
    private readonly INewsFeed _feed;
    private readonly ICorporateClock _clock;

    public PublishNewsModel(ISessionIdentity session, INewsEditorial editorial, INewsFeed feed, ICorporateClock clock)
    {
        _session = session;
        _editorial = editorial;
        _feed = feed;
        _clock = clock;
    }

    public bool IsEdit { get; private set; }

    public Guid? NewsItemId { get; private set; }

    [BindProperty]
    [Required]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    [Required]
    public string Body { get; set; } = string.Empty;

    [BindProperty]
    public DateOnly PublishedOn { get; set; }

    [BindProperty]
    public NewsCategory Category { get; set; } = NewsCategory.General;

    [BindProperty]
    public bool Featured { get; set; }

    [TempData]
    public string? Message { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid? id, CancellationToken ct)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            return Forbid();

        if (id is null)
        {
            PublishedOn = _clock.TodayInMadrid();
            return Page();
        }

        var existing = await _feed.ReadAsync(id.Value, ct);
        if (existing is null)
        {
            Message = "Only a published news item can be edited (INT-004, CON-012).";
            return Page();
        }

        IsEdit = true;
        NewsItemId = existing.NewsItemId;
        Title = existing.Title;
        Body = existing.Body;
        PublishedOn = existing.PublishedOn;
        Category = existing.Category;
        Featured = existing.IsFeatured;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid? id, CancellationToken ct)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            return Forbid();

        if (!ModelState.IsValid)
        {
            Message = "The title, body, date and category are all required (UC-006 A1).";
            return Page();
        }

        var draft = new NewsDraft(Title, Body, PublishedOn, Category);

        try
        {
            if (id is null)
                await _editorial.PublishAsync(draft, Featured, actor.AdUserId, ct);
            else
                await _editorial.EditAsync(id.Value, draft, Featured, actor.AdUserId, ct);
        }
        catch (ArgumentException ex)
        {
            Message = ex.Message;
            return Page();
        }
        catch (InvalidOperationException ex)
        {
            Message = ex.Message;
            return Page();
        }

        return RedirectToPage("/News");
    }
}
