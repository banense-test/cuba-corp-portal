using CubaCorpPortal.Controllers;
using CubaCorpPortal.Directory;
using CubaCorpPortal.News;
using CubaCorpPortal.Platform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CubaCorpPortal.Pages;

/// <summary>
/// CLS-003 NewsPage - UC-005 for every employee, with the HR actions of UC-007 (edit),
/// UC-008 (unpublish) and UC-009 (feature) rendered for a member of the HR AD group only.
/// </summary>
public class NewsModel : PageModel
{
    private readonly ISessionIdentity _session;
    private readonly INewsFeed _feed;
    private readonly INewsEditorial _editorial;
    private readonly IPersonLookup _people;

    public NewsModel(ISessionIdentity session, INewsFeed feed, INewsEditorial editorial, IPersonLookup people)
    {
        _session = session;
        _feed = feed;
        _editorial = editorial;
        _people = people;
    }

    public bool IsHr { get; private set; }

    public bool Unreadable { get; private set; }

    public NewsCategory? ActiveCategory { get; private set; }

    public IReadOnlyList<NewsItem> Items { get; private set; } = Array.Empty<NewsItem>();

    public NewsItem? Featured { get; private set; }

    private Dictionary<string, string> _names = new(StringComparer.Ordinal);

    [TempData]
    public string? Message { get; set; }

    public string ChipClass(NewsCategory? category)
        => ActiveCategory == category ? "active" : string.Empty;

    public string AuthorName(string adUserId)
        => _names.TryGetValue(adUserId, out var name) && !string.IsNullOrWhiteSpace(name) ? name : adUserId;

    public async Task OnGetAsync(string? category, CancellationToken ct)
    {
        var actor = _session.Current();
        IsHr = actor.IsHr;

        if (!NewsController.TryParseCategory(category, out var parsed))
            Message = "Not one of the four news categories: General, HR, IT, Events (FR-008).";
        else
            ActiveCategory = parsed;

        try
        {
            Items = await _feed.ListAsync(ActiveCategory, ct);
            Featured = await _feed.FeaturedAsync(ct);
            await ResolveAuthorsAsync(ct);
        }
        catch (Exception)
        {
            Unreadable = true;
        }
    }

    public async Task<IActionResult> OnPostUnpublishAsync(Guid id, CancellationToken ct)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            return Forbid();

        await _editorial.UnpublishAsync(id, actor.AdUserId, ct);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostFeatureAsync(Guid id, bool flag, CancellationToken ct)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            return Forbid();

        await _editorial.SetFeaturedAsync(id, flag, actor.AdUserId, ct);
        return RedirectToPage();
    }

    private async Task ResolveAuthorsAsync(CancellationToken ct)
    {
        var ids = Items.Select(i => i.AuthorAdUserId).Distinct(StringComparer.Ordinal).ToList();
        if (ids.Count == 0)
            return;

        try
        {
            var resolved = await _people.ResolveNamesAsync(ids, ct);
            _names = resolved.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        }
        catch (DirectoryUnavailableException)
        {
            // The author name falls back to the AD user id: the news still renders (CON-002).
        }
    }
}
