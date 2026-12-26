using CubaCorpPortal.News;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Controllers;

/// <summary>
/// CLS-016 PublishNewsController - UC-006 publish, UC-007 edit, UC-008 unpublish and UC-009
/// feature or unfeature. Every action is an HR action (CON-011) and every one of them is
/// audited by INewsEditorial in the caller's transaction (NFR-001). Nothing here deletes a
/// news item: unpublishing hides it and keeps the record (CON-012).
/// </summary>
public sealed class PublishNewsController
{
    private readonly ISessionIdentity _session;
    private readonly INewsEditorial _editorial;

    public PublishNewsController(ISessionIdentity session, INewsEditorial editorial)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(editorial);
        _session = session;
        _editorial = editorial;
    }

    public Task<NewsItem> PublishAsync(NewsDraft draft, bool featured, CancellationToken ct = default)
        => _editorial.PublishAsync(draft, featured, RequireHr("Publishing news").AdUserId, ct);

    public Task<NewsItem> EditAsync(Guid newsItemId, NewsDraft draft, bool featured, CancellationToken ct = default)
        => _editorial.EditAsync(newsItemId, draft, featured, RequireHr("Editing published news").AdUserId, ct);

    public Task<NewsItem> UnpublishAsync(Guid newsItemId, CancellationToken ct = default)
        => _editorial.UnpublishAsync(newsItemId, RequireHr("Unpublishing news").AdUserId, ct);

    public Task<NewsItem> SetFeaturedAsync(Guid newsItemId, bool flag, CancellationToken ct = default)
        => _editorial.SetFeaturedAsync(newsItemId, flag, RequireHr("Featuring a news item").AdUserId, ct);

    private SessionIdentity RequireHr(string action)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            throw new HrRequiredException(action);

        return actor;
    }
}
