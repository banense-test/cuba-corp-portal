using CubaCorpPortal.Audit;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.News;

/// <summary>
/// CLS-037 NewsEditorialService. Publish, edit, unpublish and feature each write one
/// audit row in the same transaction (NFR-001, R005). No operation deletes a news item
/// (CON-012); at most one item holds the featured flag, and the flag is only ever set
/// by HR - never by a rule (CON-013, FR-010).
/// </summary>
public sealed class NewsEditorialService : INewsEditorial
{
    private readonly INewsStore _store;
    private readonly IAuditedWrite _audit;
    private readonly ICorporateClock _clock;
    private readonly IPortalStore _portal;

    public NewsEditorialService(
        INewsStore store,
        IAuditedWrite audit,
        ICorporateClock clock,
        IPortalStore portal)
    {
        _store = store;
        _audit = audit;
        _clock = clock;
        _portal = portal;
    }

    public Task<NewsItem> PublishAsync(NewsDraft draft, bool featured, string actorAdUserId, CancellationToken ct = default)
    {
        ValidateDraft(draft);

        return _portal.InTransactionAsync(async (_, token) =>
        {
            // CON-013: featuring one un-features the previous one, in the same transaction.
            if (featured)
                await _store.ClearFeaturedAsync(token).ConfigureAwait(false);

            var now = _clock.UtcNow();
            var item = await _store.InsertAsync(new NewsItem
            {
                NewsItemId = Guid.NewGuid(),
                Title = draft.Title.Trim(),
                Body = draft.Body,
                PublishedOn = draft.PublishedOn,
                Category = draft.Category,
                State = NewsState.Published,
                IsFeatured = featured,
                AuthorAdUserId = actorAdUserId,
                PublishedAtUtc = now
            }, token).ConfigureAwait(false);

            await _audit.AppendAsync(new AuditEntry
            {
                AuditedType = AuditedType.News,
                AuditedId = item.NewsItemId.ToString(),
                Action = AuditAction.Publish,
                ActorAdUserId = actorAdUserId,
                OccurredAtUtc = now
            }, token).ConfigureAwait(false);

            return item;
        }, ct);
    }

    public Task<NewsItem> EditAsync(Guid newsItemId, NewsDraft draft, bool featured, string actorAdUserId, CancellationToken ct = default)
    {
        ValidateDraft(draft);

        return _portal.InTransactionAsync(async (_, token) =>
        {
            // INT-004 precondition: the item is published. An unpublished item is not editable;
            // it stays hidden and keeps the audit trail it already holds (CON-012, FR-003).
            var existing = await _store.ReadPublishedAsync(newsItemId, token).ConfigureAwait(false)
                ?? throw new InvalidOperationException(
                    $"News item {newsItemId} is not published and cannot be edited (INT-004, CON-012).");

            if (featured)
                await _store.ClearFeaturedAsync(token).ConfigureAwait(false);

            var now = _clock.UtcNow();
            var item = await _store.UpdateAsync(existing with
            {
                Title = draft.Title.Trim(),
                Body = draft.Body,
                PublishedOn = draft.PublishedOn,
                Category = draft.Category,
                IsFeatured = featured
            }, token).ConfigureAwait(false);

            await _audit.AppendAsync(new AuditEntry
            {
                AuditedType = AuditedType.News,
                AuditedId = item.NewsItemId.ToString(),
                Action = AuditAction.Edit,
                ActorAdUserId = actorAdUserId,
                OccurredAtUtc = now
            }, token).ConfigureAwait(false);

            return item;
        }, ct);
    }

    public Task<NewsItem> UnpublishAsync(Guid newsItemId, string actorAdUserId, CancellationToken ct = default)
        => _portal.InTransactionAsync(async (_, token) =>
        {
            var existing = await _store.ReadAsync(newsItemId, token).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"News item {newsItemId} was not found.");

            var now = _clock.UtcNow();

            // CON-012: hide, never delete. CON-013: unpublishing the featured item
            // un-features it; no other item is promoted to take its place.
            var item = await _store.UpdateAsync(existing with
            {
                State = NewsState.Unpublished,
                IsFeatured = false
            }, token).ConfigureAwait(false);

            await _audit.AppendAsync(new AuditEntry
            {
                AuditedType = AuditedType.News,
                AuditedId = item.NewsItemId.ToString(),
                Action = AuditAction.Unpublish,
                ActorAdUserId = actorAdUserId,
                OccurredAtUtc = now
            }, token).ConfigureAwait(false);

            return item;
        }, ct);

    public Task<NewsItem> SetFeaturedAsync(Guid newsItemId, bool flag, string actorAdUserId, CancellationToken ct = default)
        => _portal.InTransactionAsync(async (_, token) =>
        {
            var existing = await _store.ReadAsync(newsItemId, token).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"News item {newsItemId} was not found.");

            if (flag && existing.State != NewsState.Published)
                throw new InvalidOperationException(
                    "CON-013: only a published news item can be featured.");

            if (flag)
                await _store.ClearFeaturedAsync(token).ConfigureAwait(false);

            var now = _clock.UtcNow();
            var item = await _store.UpdateAsync(existing with { IsFeatured = flag }, token).ConfigureAwait(false);

            await _audit.AppendAsync(new AuditEntry
            {
                AuditedType = AuditedType.News,
                AuditedId = item.NewsItemId.ToString(),
                Action = AuditAction.Feature,
                ActorAdUserId = actorAdUserId,
                OccurredAtUtc = now
            }, token).ConfigureAwait(false);

            return item;
        }, ct);

    private static void ValidateDraft(NewsDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);

        if (string.IsNullOrWhiteSpace(draft.Title))
            throw new ArgumentException("UC-006 A1: the title is required.", nameof(draft));

        if (string.IsNullOrWhiteSpace(draft.Body))
            throw new ArgumentException("UC-006 A1: the body is required.", nameof(draft));
    }
}
