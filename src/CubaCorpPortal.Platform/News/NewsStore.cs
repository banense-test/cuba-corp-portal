using CubaCorpPortal.Platform;

namespace CubaCorpPortal.News;

/// <summary>The Npgsql repository over TBL-003 news_item. No delete statement exists (CON-012).</summary>
public sealed class NewsStore : INewsStore
{
    private const string SelectColumns =
        "news_item_id, title, body, published_on, category, state, is_featured, " +
        "author_ad_user_id, published_at_utc";

    private readonly IPortalSession _session;

    public NewsStore(IPortalStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _session = store.Session;
    }

    public async Task<IReadOnlyList<NewsItem>> ListPublishedAsync(NewsCategory? category, CancellationToken ct = default)
    {
        var parameters = new Dictionary<string, object?>();
        var sql = $"SELECT {SelectColumns} FROM news_item WHERE state = 'Published'";

        if (category is not null)
        {
            sql += " AND category = @category";
            parameters["@category"] = category.Value.ToString();
        }

        sql += " ORDER BY published_on DESC, published_at_utc DESC";

        var rows = await _session.ReadAsync(sql, parameters, ct).ConfigureAwait(false);
        return rows.Select(Map).ToList();
    }

    public async Task<NewsItem?> FeaturedAsync(CancellationToken ct = default)
    {
        var rows = await _session.ReadAsync(
            $"SELECT {SelectColumns} FROM news_item WHERE is_featured = true AND state = 'Published'",
            new Dictionary<string, object?>(),
            ct).ConfigureAwait(false);

        return rows.Count == 0 ? null : Map(rows[0]);
    }

    public async Task<NewsItem?> ReadPublishedAsync(Guid newsItemId, CancellationToken ct = default)
    {
        var rows = await _session.ReadAsync(
            $"SELECT {SelectColumns} FROM news_item WHERE news_item_id = @news_item_id AND state = 'Published'",
            new Dictionary<string, object?> { ["@news_item_id"] = newsItemId },
            ct).ConfigureAwait(false);

        return rows.Count == 0 ? null : Map(rows[0]);
    }

    public Task<NewsItem?> ReadAsync(Guid newsItemId, CancellationToken ct = default)
        => ReadByPredicateAsync("news_item_id = @news_item_id", newsItemId, ct);

    public async Task<NewsItem> InsertAsync(NewsItem item, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        var rows = await _session.QueryAsync(
            "INSERT INTO news_item (news_item_id, title, body, published_on, category, state, " +
            " is_featured, author_ad_user_id, published_at_utc) " +
            "VALUES (@news_item_id, @title, @body, @published_on, @category, @state, " +
            "        @is_featured, @author_ad_user_id, @published_at_utc) " +
            $"RETURNING {SelectColumns}",
            Parameters(item),
            ct).ConfigureAwait(false);

        return Map(rows[0]);
    }

    public async Task<NewsItem> UpdateAsync(NewsItem item, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        var rows = await _session.QueryAsync(
            "UPDATE news_item SET title = @title, body = @body, published_on = @published_on, " +
            " category = @category, state = @state, is_featured = @is_featured " +
            "WHERE news_item_id = @news_item_id " +
            $"RETURNING {SelectColumns}",
            Parameters(item),
            ct).ConfigureAwait(false);

        if (rows.Count != 1)
            throw new InvalidOperationException($"News item {item.NewsItemId} was not found.");

        return Map(rows[0]);
    }

    public Task ClearFeaturedAsync(CancellationToken ct = default)
        => _session.ExecuteAsync(
            "UPDATE news_item SET is_featured = false WHERE is_featured = true",
            new Dictionary<string, object?>(),
            ct);

    private async Task<NewsItem?> ReadByPredicateAsync(string predicate, Guid newsItemId, CancellationToken ct)
    {
        var rows = await _session.ReadAsync(
            $"SELECT {SelectColumns} FROM news_item WHERE {predicate}",
            new Dictionary<string, object?> { ["@news_item_id"] = newsItemId },
            ct).ConfigureAwait(false);

        return rows.Count == 0 ? null : Map(rows[0]);
    }

    private static Dictionary<string, object?> Parameters(NewsItem item) => new()
    {
        ["@news_item_id"] = item.NewsItemId,
        ["@title"] = item.Title,
        ["@body"] = item.Body,
        ["@published_on"] = item.PublishedOn,
        ["@category"] = item.Category.ToString(),
        ["@state"] = item.State.ToString(),
        ["@is_featured"] = item.IsFeatured,
        ["@author_ad_user_id"] = item.AuthorAdUserId,
        ["@published_at_utc"] = item.PublishedAtUtc
    };

    private static NewsItem Map(IReadOnlyDictionary<string, object?> row) => new()
    {
        NewsItemId = row.GetGuid("news_item_id"),
        Title = row.GetRequiredString("title"),
        Body = row.GetRequiredString("body"),
        PublishedOn = row.GetDate("published_on"),
        Category = Enum.Parse<NewsCategory>(row.GetRequiredString("category")),
        State = Enum.Parse<NewsState>(row.GetRequiredString("state")),
        IsFeatured = Convert.ToBoolean(row["is_featured"]),
        AuthorAdUserId = row.GetRequiredString("author_ad_user_id"),
        PublishedAtUtc = row.GetInstant("published_at_utc")
    };
}
