namespace CubaCorpPortal.News;

/// <summary>
/// CLS-036 NewsFeedService. The employee read path: published items only, newest first,
/// zero or one featured item. It writes nothing (CON-012).
/// </summary>
public sealed class NewsFeedService : INewsFeed
{
    private readonly INewsStore _store;

    public NewsFeedService(INewsStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _store = store;
    }

    public Task<IReadOnlyList<NewsItem>> ListAsync(NewsCategory? category, CancellationToken ct = default)
        => _store.ListPublishedAsync(category, ct);

    public Task<NewsItem?> FeaturedAsync(CancellationToken ct = default)
        => _store.FeaturedAsync(ct);

    public Task<NewsItem?> ReadAsync(Guid newsItemId, CancellationToken ct = default)
        => _store.ReadPublishedAsync(newsItemId, ct);
}
