using CubaCorpPortal.News;

namespace CubaCorpPortal.Tests.Fakes;

/// <summary>
/// In-memory INewsStore with the store's semantics: ux_news_featured refuses a second
/// featured row, and there is no delete operation at all (CON-012).
/// </summary>
public sealed class FakeNewsStore : INewsStore
{
    private readonly List<NewsItem> _items = new();

    public IReadOnlyList<NewsItem> Items => _items;

    public Task<IReadOnlyList<NewsItem>> ListPublishedAsync(NewsCategory? category, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<NewsItem>>(
            _items.Where(i => i.State == NewsState.Published && (category is null || i.Category == category))
                  .OrderByDescending(i => i.PublishedOn)
                  .ThenByDescending(i => i.PublishedAtUtc)
                  .ToList());

    public Task<NewsItem?> FeaturedAsync(CancellationToken ct = default)
        => Task.FromResult(_items.FirstOrDefault(i => i.IsFeatured && i.State == NewsState.Published));

    public Task<NewsItem?> ReadPublishedAsync(Guid newsItemId, CancellationToken ct = default)
        => Task.FromResult(_items.FirstOrDefault(i => i.NewsItemId == newsItemId && i.State == NewsState.Published));

    public Task<NewsItem?> ReadAsync(Guid newsItemId, CancellationToken ct = default)
        => Task.FromResult(_items.FirstOrDefault(i => i.NewsItemId == newsItemId));

    public Task<NewsItem> InsertAsync(NewsItem item, CancellationToken ct = default)
    {
        if (item.IsFeatured && _items.Any(i => i.IsFeatured))
            throw new InvalidOperationException("ux_news_featured refused a second featured row (CON-013).");

        _items.Add(item);
        return Task.FromResult(item);
    }

    public Task<NewsItem> UpdateAsync(NewsItem item, CancellationToken ct = default)
    {
        if (item.IsFeatured && _items.Any(i => i.IsFeatured && i.NewsItemId != item.NewsItemId))
            throw new InvalidOperationException("ux_news_featured refused a second featured row (CON-013).");

        var index = _items.FindIndex(i => i.NewsItemId == item.NewsItemId);
        _items[index] = item;
        return Task.FromResult(item);
    }

    public Task ClearFeaturedAsync(CancellationToken ct = default)
    {
        for (var i = 0; i < _items.Count; i++)
            _items[i] = _items[i] with { IsFeatured = false };

        return Task.CompletedTask;
    }
}
