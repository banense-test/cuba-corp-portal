namespace CubaCorpPortal.News;

/// <summary>
/// INT-003 INewsFeed (COMP-004). Published items only, newest first, optionally narrowed
/// to one category; zero or one featured item (CON-012, CON-013).
/// </summary>
public interface INewsFeed
{
    Task<IReadOnlyList<NewsItem>> ListAsync(NewsCategory? category, CancellationToken ct = default);

    Task<NewsItem?> FeaturedAsync(CancellationToken ct = default);

    Task<NewsItem?> ReadAsync(Guid newsItemId, CancellationToken ct = default);
}

/// <summary>
/// INT-004 INewsEditorial (COMP-004). Every operation writes its audit row in the same
/// transaction (NFR-001). No operation deletes a news item (CON-012).
/// </summary>
public interface INewsEditorial
{
    Task<NewsItem> PublishAsync(NewsDraft draft, bool featured, string actorAdUserId, CancellationToken ct = default);

    Task<NewsItem> EditAsync(Guid newsItemId, NewsDraft draft, bool featured, string actorAdUserId, CancellationToken ct = default);

    Task<NewsItem> UnpublishAsync(Guid newsItemId, string actorAdUserId, CancellationToken ct = default);

    Task<NewsItem> SetFeaturedAsync(Guid newsItemId, bool flag, string actorAdUserId, CancellationToken ct = default);
}

/// <summary>The repository over TBL-003 news_item. It has no delete operation (CON-012).</summary>
public interface INewsStore
{
    Task<IReadOnlyList<NewsItem>> ListPublishedAsync(NewsCategory? category, CancellationToken ct = default);
    Task<NewsItem?> FeaturedAsync(CancellationToken ct = default);
    Task<NewsItem?> ReadPublishedAsync(Guid newsItemId, CancellationToken ct = default);
    Task<NewsItem?> ReadAsync(Guid newsItemId, CancellationToken ct = default);
    Task<NewsItem> InsertAsync(NewsItem item, CancellationToken ct = default);
    Task<NewsItem> UpdateAsync(NewsItem item, CancellationToken ct = default);
    Task ClearFeaturedAsync(CancellationToken ct = default);
}
