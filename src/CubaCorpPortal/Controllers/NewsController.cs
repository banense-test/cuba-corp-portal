using CubaCorpPortal.News;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Controllers;

/// <summary>
/// CLS-014 NewsController - UC-005 (the newest-first feed, the category filter and the
/// featured banner) and the featured flag of UC-009. Read-only for employees: no comment, no
/// reaction, no archive (FR-008). The flag is never set by a rule (CON-013, FR-010).
/// </summary>
public sealed class NewsController
{
    private readonly ISessionIdentity _session;
    private readonly INewsFeed _feed;
    private readonly INewsEditorial _editorial;

    public NewsController(ISessionIdentity session, INewsFeed feed, INewsEditorial editorial)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(feed);
        ArgumentNullException.ThrowIfNull(editorial);
        _session = session;
        _feed = feed;
        _editorial = editorial;
    }

    /// <summary>Published items only, newest first, optionally narrowed to one category.</summary>
    public Task<IReadOnlyList<NewsItem>> ListAsync(NewsCategory? category, CancellationToken ct = default)
    {
        _session.Current();
        return _feed.ListAsync(category, ct);
    }

    /// <summary>Zero or one featured item - never two (CON-013).</summary>
    public Task<NewsItem?> FeaturedAsync(CancellationToken ct = default)
    {
        _session.Current();
        return _feed.FeaturedAsync(ct);
    }

    /// <summary>One published item, or nothing when it is unpublished or unknown.</summary>
    public Task<NewsItem?> ReadAsync(Guid newsItemId, CancellationToken ct = default)
    {
        _session.Current();
        return _feed.ReadAsync(newsItemId, ct);
    }

    /// <summary>HR sets or clears the featured flag; featuring one un-features the previous one.</summary>
    public Task<NewsItem> SetFeaturedAsync(Guid newsItemId, bool flag, CancellationToken ct = default)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            throw new HrRequiredException("Featuring a news item");

        return _editorial.SetFeaturedAsync(newsItemId, flag, actor.AdUserId, ct);
    }

    /// <summary>
    /// The category chip the feed was asked for. Absent is no filter; a value outside the
    /// four declared categories is refused, never silently turned into no filter
    /// (Implementation Model#F6, FR-008).
    /// </summary>
    public static bool TryParseCategory(string? text, out NewsCategory? category)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            category = null;
            return true;
        }

        if (NewsCategoryText.TryParse(text, out var parsed))
        {
            category = parsed;
            return true;
        }

        category = null;
        return false;
    }
}
