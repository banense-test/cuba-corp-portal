using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Audit;

/// <summary>The Npgsql repository over TBL-002 audit_record. Explicit parameterised SQL.</summary>
public sealed class AuditStore : IAuditStore
{
    private const string Insert =
        "INSERT INTO audit_record " +
        "(audit_id, audited_type, audited_id, action, actor_ad_user_id, occurred_at_utc, " +
        " previous_value, reason) " +
        "VALUES (@audit_id, @audited_type, @audited_id, @action, @actor_ad_user_id, " +
        "        @occurred_at_utc, @previous_value, @reason)";

    private readonly IPortalSession _session;

    public AuditStore(IPortalStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _session = store.Session;
    }

    public async Task<AuditEntry> InsertAsync(AuditEntry entry, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(entry);

        await _session.ExecuteAsync(
            Insert,
            new Dictionary<string, object?>
            {
                ["@audit_id"] = entry.AuditId,
                ["@audited_type"] = entry.AuditedType.ToString(),
                ["@audited_id"] = entry.AuditedId,
                ["@action"] = entry.Action.ToString(),
                ["@actor_ad_user_id"] = entry.ActorAdUserId,
                ["@occurred_at_utc"] = entry.OccurredAtUtc,
                ["@previous_value"] = entry.PreviousValue,
                ["@reason"] = entry.Reason
            },
            ct).ConfigureAwait(false);

        return entry;
    }
}
