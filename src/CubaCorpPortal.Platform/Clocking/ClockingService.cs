using System.Globalization;
using CubaCorpPortal.Audit;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Clocking;

/// <summary>
/// CLS-019 ClockingService - offers IClockDay. One status read and one insert in one
/// transaction (NFR-002). The recorded time is the server's UTC time at the first
/// accepted request, never a time the browser supplies (R003).
/// </summary>
public sealed class ClockingService : IClockDay
{
    private readonly IClockingDayStore _store;
    private readonly IAuditedWrite _audit;
    private readonly ICorporateClock _clock;
    private readonly IPortalStore _portal;

    public ClockingService(
        IClockingDayStore store,
        IAuditedWrite audit,
        ICorporateClock clock,
        IPortalStore portal)
    {
        _store = store;
        _audit = audit;
        _clock = clock;
        _portal = portal;
    }

    public async Task<ClockingDayStatus> StatusTodayAsync(string adUserId, CancellationToken ct = default)
        => await StatusAsync(adUserId, _clock.TodayInMadrid(), ct).ConfigureAwait(false);

    public async Task<ClockingDayStatus> StatusAsync(string adUserId, DateOnly workDate, CancellationToken ct = default)
    {
        var day = await LoadDayAsync(adUserId, workDate, ct).ConfigureAwait(false);
        return ClockingDayStatus.From(day);
    }

    public Task<ClockingDayStatus> PressAsync(string adUserId, Guid pressId, CancellationToken ct = default)
    {
        if (pressId == Guid.Empty)
            throw new ArgumentException("A press carries a client-generated press identifier (R003).", nameof(pressId));

        var workDate = _clock.TodayInMadrid();

        return _portal.InTransactionAsync(async (_, token) =>
        {
            var day = await LoadDayAsync(adUserId, workDate, token).ConfigureAwait(false);

            // R003: a replayed press resolves to the stored record - no second row.
            if (day.HoldsPress(pressId))
                return ClockingDayStatus.From(day);

            if (day.IsComplete)
                throw new ClockingDayCompleteException(adUserId, workDate);

            var now = _clock.UtcNow();
            var effective = day.Effective;

            var record = new ClockingRecord
            {
                ClockingId = Guid.NewGuid(),
                AdUserId = adUserId,
                WorkDate = workDate,
                PressId = pressId,
                ClockInUtc = effective?.ClockInUtc ?? now,
                ClockOutUtc = day.IsOpen ? now : null,
                Source = ClockingSource.Employee,
                RecordedBy = adUserId,
                RecordedAtUtc = now
            };

            try
            {
                await _store.AppendAsync(record, token).ConfigureAwait(false);
            }
            catch (ClockingDayPairConflictException)
            {
                // Two requests in flight: the store's day-pair index refused the second
                // employee row. Re-read the day and apply the rule to what the store holds.
                var reloaded = await LoadDayAsync(adUserId, workDate, token).ConfigureAwait(false);
                if (reloaded.IsComplete)
                    throw new ClockingDayCompleteException(adUserId, workDate);

                throw;
            }

            var updated = await LoadDayAsync(adUserId, workDate, token).ConfigureAwait(false);
            return ClockingDayStatus.From(updated);
        }, ct);
    }

    public Task<ClockingDayStatus> CorrectAsync(
        string adUserId,
        DateOnly workDate,
        CorrectedTimes times,
        string reason,
        string actorAdUserId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ReasonRequiredException();

        if (string.IsNullOrWhiteSpace(actorAdUserId))
            throw new ArgumentException("The actor of an audited write is named (NFR-001).", nameof(actorAdUserId));

        // CON-006: the pair belongs to one calendar date and never crosses midnight.
        if (times.ClockOut is not null && times.ClockOut <= times.ClockIn)
            throw new DayShapeInvalidException("The clock-out must be later than the clock-in on the same calendar date (CON-006).");

        var clockInUtc = _clock.ToUtc(workDate.ToDateTime(times.ClockIn), workDate);
        var clockOutUtc = times.ClockOut is null
            ? (DateTimeOffset?)null
            : _clock.ToUtc(workDate.ToDateTime(times.ClockOut.Value), workDate);

        return _portal.InTransactionAsync(async (_, token) =>
        {
            var day = await LoadDayAsync(adUserId, workDate, token).ConfigureAwait(false);
            var effective = day.Effective;
            var now = _clock.UtcNow();
            var isInsert = effective is null;
            var previousValue = isInsert ? null : Describe(effective!);

            var record = new ClockingRecord
            {
                ClockingId = Guid.NewGuid(),
                AdUserId = adUserId,
                WorkDate = workDate,
                PressId = null,
                ClockInUtc = clockInUtc,
                ClockOutUtc = clockOutUtc,
                Source = isInsert ? ClockingSource.HrInsertion : ClockingSource.HrCorrection,
                RecordedBy = actorAdUserId,
                RecordedAtUtc = now,
                PreviousValue = previousValue,
                Reason = reason.Trim()
            };

            // CON-010: APPEND a record - the earlier record is never updated and never deleted.
            await _store.AppendAsync(record, token).ConfigureAwait(false);

            // NFR-001, R005: the audit row is written in the same transaction; if it cannot
            // be written the transaction rolls back and the correction does not land.
            await _audit.AppendAsync(new AuditEntry
            {
                AuditedType = AuditedType.Clocking,
                AuditedId = record.ClockingId.ToString(),
                Action = isInsert ? AuditAction.Insert : AuditAction.Correct,
                ActorAdUserId = actorAdUserId,
                OccurredAtUtc = now,
                PreviousValue = isInsert ? null : previousValue,
                Reason = record.Reason
            }, token).ConfigureAwait(false);

            var updated = await LoadDayAsync(adUserId, workDate, token).ConfigureAwait(false);
            return ClockingDayStatus.From(updated);
        }, ct);
    }

    public async Task<IReadOnlyList<ClockingDay>> OwnMonthAsync(
        string adUserId,
        YearMonth month,
        CancellationToken ct = default)
    {
        var records = await _store.LoadMonthAsync(month.FirstDay, month.LastDay, ct).ConfigureAwait(false);

        return records
            .Where(r => string.Equals(r.AdUserId, adUserId, StringComparison.Ordinal))
            .GroupBy(r => r.WorkDate)
            .OrderByDescending(g => g.Key)
            .Select(g =>
            {
                var day = new ClockingDay(adUserId, g.Key);
                foreach (var record in g.OrderBy(r => r.AppendSeq))
                    day.Append(record);
                return day;
            })
            .ToList();
    }

    private async Task<ClockingDay> LoadDayAsync(string adUserId, DateOnly workDate, CancellationToken ct)
    {
        var records = await _store.LoadDayAsync(adUserId, workDate, ct).ConfigureAwait(false);
        var day = new ClockingDay(adUserId, workDate);
        foreach (var record in records.OrderBy(r => r.AppendSeq))
            day.Append(record);
        return day;
    }

    /// <summary>The previous value an audit row carries: the day as it stood, in Madrid time.</summary>
    private string Describe(ClockingRecord record)
    {
        var clockIn = _clock.ToLocal(record.ClockInUtc).ToString("HH:mm", CultureInfo.InvariantCulture);
        var clockOut = record.ClockOutUtc is null
            ? ""
            : _clock.ToLocal(record.ClockOutUtc.Value).ToString("HH:mm", CultureInfo.InvariantCulture);
        return $"{clockIn}-{clockOut}";
    }
}
