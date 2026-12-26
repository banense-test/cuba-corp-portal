namespace CubaCorpPortal.News;

/// <summary>FR-008, FR-011: the four news categories in use.</summary>
public enum NewsCategory
{
    General,
    HR,
    IT,
    Events
}

/// <summary>CON-012: news has a state, not a delete. Unpublish keeps the record.</summary>
public enum NewsState
{
    Published,
    Unpublished
}

/// <summary>CLS-038 NewsItem - TBL-003. No delete operation exists on this type (CON-012).</summary>
public sealed record NewsItem
{
    public required Guid NewsItemId { get; init; }
    public required string Title { get; init; }
    public required string Body { get; init; }
    public required DateOnly PublishedOn { get; init; }
    public required NewsCategory Category { get; init; }
    public required NewsState State { get; init; }

    /// <summary>CON-013: at most one row holds this flag, held by ux_news_featured.</summary>
    public bool IsFeatured { get; init; }

    public required string AuthorAdUserId { get; init; }
    public required DateTimeOffset PublishedAtUtc { get; init; }
}

/// <summary>UC-006: the fields the publishing form submits.</summary>
public sealed record NewsDraft(string Title, string Body, DateOnly PublishedOn, NewsCategory Category);
