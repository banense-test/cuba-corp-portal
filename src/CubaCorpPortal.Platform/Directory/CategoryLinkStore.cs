using CubaCorpPortal.Audit;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Directory;

/// <summary>
/// CLS-028 CategoryLinkStore. The only write the portal makes about a person: assign or
/// clear the worker category, audited in the same transaction (NFR-001, R005).
/// Nothing is ever written to Active Directory (CON-002).
/// </summary>
public sealed class CategoryLinkStore : ICategoryLink
{
    private readonly ICategoryLinkStore _store;
    private readonly IAuditedWrite _audit;
    private readonly ICorporateClock _clock;
    private readonly IPortalStore _portal;

    public CategoryLinkStore(
        ICategoryLinkStore store,
        IAuditedWrite audit,
        ICorporateClock clock,
        IPortalStore portal)
    {
        _store = store;
        _audit = audit;
        _clock = clock;
        _portal = portal;
    }

    public Task<IReadOnlyDictionary<string, WorkerCategory>> ForUserIdsAsync(
        IReadOnlyCollection<string> adUserIds,
        CancellationToken ct = default)
        => _store.SelectForAsync(adUserIds, ct);

    public Task AssignAsync(string adUserId, WorkerCategory category, string actorAdUserId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(adUserId))
            throw new ArgumentException("An AD user id is required (CON-016).", nameof(adUserId));

        return _portal.InTransactionAsync(async (_, token) =>
        {
            await _store.UpsertAsync(adUserId, category, token).ConfigureAwait(false);

            await _audit.AppendAsync(new AuditEntry
            {
                AuditedType = AuditedType.Category,
                AuditedId = adUserId,
                Action = AuditAction.CategorySet,
                ActorAdUserId = actorAdUserId,
                OccurredAtUtc = _clock.UtcNow()
            }, token).ConfigureAwait(false);

            return true;
        }, ct);
    }

    public Task ClearAsync(string adUserId, string actorAdUserId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(adUserId))
            throw new ArgumentException("An AD user id is required (CON-016).", nameof(adUserId));

        return _portal.InTransactionAsync(async (_, token) =>
        {
            await _store.DeleteAsync(adUserId, token).ConfigureAwait(false);

            await _audit.AppendAsync(new AuditEntry
            {
                AuditedType = AuditedType.Category,
                AuditedId = adUserId,
                Action = AuditAction.CategoryCleared,
                ActorAdUserId = actorAdUserId,
                OccurredAtUtc = _clock.UtcNow()
            }, token).ConfigureAwait(false);

            return true;
        }, ct);
    }
}
