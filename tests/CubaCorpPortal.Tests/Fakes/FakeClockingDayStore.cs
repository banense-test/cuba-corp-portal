using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Tests.Fakes;

/// <summary>
/// In-memory IClockingDayStore with the store's semantics: the press key, the day-pair
/// partial unique indexes and the append order.
/// </summary>
public sealed class FakeClockingDayStore : IClockingDayStore
{
    private readonly List<ClockingRecord> _records = new();
    private long _seq;

    public IReadOnlyList<ClockingRecord> Records => _records;

    public Task<IReadOnlyList<ClockingRecord>> LoadDayAsync(string adUserId, DateOnly workDate, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<ClockingRecord>>(
            _records.Where(r => r.AdUserId == adUserId && r.WorkDate == workDate)
                    .OrderBy(r => r.AppendSeq).ToList());

    public Task<ClockingRecord> AppendAsync(ClockingRecord record, CancellationToken ct = default)
    {
        if (record.PressId is not null)
        {
            var stored = _records.FirstOrDefault(r =>
                r.AdUserId == record.AdUserId && r.WorkDate == record.WorkDate && r.PressId == record.PressId);

            if (stored is not null)
                return Task.FromResult(stored);
        }

        if (record.Source == ClockingSource.Employee)
        {
            var sameShape = _records.Any(r =>
                r.AdUserId == record.AdUserId && r.WorkDate == record.WorkDate &&
                r.Source == ClockingSource.Employee &&
                (r.ClockOutUtc is null) == (record.ClockOutUtc is null));

            if (sameShape)
                throw new ClockingDayPairConflictException(
                    record.ClockOutUtc is null ? "ux_clocking_day_open" : "ux_clocking_day_complete",
                    new InvalidOperationException("duplicate day-pair key"));
        }

        var appended = record with { AppendSeq = ++_seq };
        _records.Add(appended);
        return Task.FromResult(appended);
    }

    public Task<IReadOnlyList<ClockingRecord>> LoadMonthAsync(DateOnly fromWorkDate, DateOnly toWorkDate, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<ClockingRecord>>(
            _records.Where(r => r.WorkDate >= fromWorkDate && r.WorkDate <= toWorkDate)
                    .OrderBy(r => r.WorkDate).ThenBy(r => r.AdUserId).ThenBy(r => r.AppendSeq).ToList());
}
