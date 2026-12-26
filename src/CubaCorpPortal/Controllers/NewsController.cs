using CubaCorpPortal.News;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Controllers;

/// <summary>
/// CLS-014 NewsController - UC-005: the newest-first feed, the category filter and the
/// featured banner. Read-only for employees: no comment, no reaction, no archive (FR-008),
/// and zero or one featured item (CON-013). The editorial actions of news - publish, edit,
/// unpublish and feature - are CLS-016 PublishNewsController's.
/// </summary>
public sealed class NewsController
{
    private readonly ISessionIdentity _session;
    private readonly INewsFeed _feed;

    public NewsController(ISessionIdentity session, INewsFeed feed)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(feed);
        _session = session;
        _feed = feed;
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
