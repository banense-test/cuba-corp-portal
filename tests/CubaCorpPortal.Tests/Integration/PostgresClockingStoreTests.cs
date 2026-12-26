using CubaCorpPortal.Audit;
using CubaCorpPortal.Clocking;
using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests.Integration;

/// <summary>
/// R003 and R005 measured against PostgreSQL 18: the store's unique indexes, the appended
/// clocking row and the single-transaction audited write are the mechanism (docs/CONTRIBUTING.md
/// section 4 "Tests"). The schema text is not the measure.
/// </summary>
public class PostgresClockingStoreTests
{
    private static readonly DateOnly June22 = new(2026, 6, 22);

    private static (ClockingService Service, PortalDataStore Portal, ClockingDayStore DayStore) Build(
        string connectionString,
        FixedClock clock,
        IAuditedWrite? audit = null)
    {
        var portal = new PortalDataStore(connectionString);
        var dayStore = new ClockingDayStore(portal);
        var auditedWrite = audit ?? new AuditedWriteService(new AuditStore(portal));
        return (new ClockingService(dayStore, auditedWrite, clock, portal), portal, dayStore);
    }

    private static async Task<long> ScalarAsync(
        PortalDataStore portal,
        string sql,
        Dictionary<string, object?>? parameters = null)
    {
        var rows = await portal.Session.ReadAsync(sql, parameters ?? new Dictionary<string, object?>());
        return Convert.ToInt64(rows[0].Values.First());
    }

    private static ClockingRecord EmployeeRecord(Guid pressId, DateTimeOffset at)
        => new()
        {
            ClockingId = Guid.NewGuid(),
            AdUserId = "m.torres",
            WorkDate = June22,
            PressId = pressId,
            ClockInUtc = at,
            ClockOutUtc = null,
            Source = ClockingSource.Employee,
            RecordedBy = "m.torres",
            RecordedAtUtc = at
        };

    [Fact]
    public async Task A_press_replayed_with_the_same_press_id_records_one_row()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var clock = new FixedClock(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero));
        var (service, portal, _) = Build(connectionString, clock);
        var pressId = Guid.NewGuid();

        var first = await service.PressAsync("m.torres", pressId);
        clock.Now = new DateTimeOffset(2026, 6, 22, 6, 32, 0, TimeSpan.Zero);
        var replay = await service.PressAsync("m.torres", pressId);

        var count = await ScalarAsync(
            portal,
            "SELECT count(*) FROM clocking_record WHERE ad_user_id = @ad_user_id AND press_id = @press_id",
            new Dictionary<string, object?> { ["@ad_user_id"] = "m.torres", ["@press_id"] = pressId });

        Assert.Equal(1L, count);
        Assert.Equal(DayState.Open, replay.State);
        Assert.Equal(first.ClockInUtc, replay.ClockInUtc);
    }

    [Fact]
    public async Task The_store_returns_the_stored_row_for_a_replayed_press_key()
    {
        // The ON CONFLICT (ad_user_id, work_date, press_id) WHERE press_id IS NOT NULL
        // DO NOTHING path of ClockingDayStore.AppendAsync, reached directly (R003).
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var portal = new PortalDataStore(connectionString);
        var store = new ClockingDayStore(portal);
        var record = EmployeeRecord(Guid.NewGuid(), new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero));

        var first = await portal.InTransactionAsync((_, ct) => store.AppendAsync(record, ct));
        var replay = await portal.InTransactionAsync((_, ct) => store.AppendAsync(record with { ClockingId = Guid.NewGuid() }, ct));

        Assert.Equal(first.ClockingId, replay.ClockingId);
        Assert.Equal(1L, await ScalarAsync(portal, "SELECT count(*) FROM clocking_record"));
    }

    [Fact]
    public async Task The_day_pair_index_refuses_a_second_open_employee_row()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var portal = new PortalDataStore(connectionString);
        var store = new ClockingDayStore(portal);
        var record = EmployeeRecord(Guid.NewGuid(), new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero));

        await portal.InTransactionAsync((_, ct) => store.AppendAsync(record, ct));

        await Assert.ThrowsAsync<ClockingDayPairConflictException>(() =>
            portal.InTransactionAsync((_, ct) => store.AppendAsync(
                record with { ClockingId = Guid.NewGuid(), PressId = Guid.NewGuid() }, ct)));

        Assert.Equal(1L, await ScalarAsync(portal, "SELECT count(*) FROM clocking_record"));
    }

    [Fact]
    public async Task A_correction_appends_the_clocking_row_and_its_audit_row_in_one_transaction()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var clock = new FixedClock(new DateTimeOffset(2026, 6, 23, 8, 0, 0, TimeSpan.Zero));
        var (service, portal, _) = Build(connectionString, clock);

        await service.CorrectAsync(
            "a.ramirez",
            June22,
            new CorrectedTimes(new TimeOnly(9, 0), new TimeOnly(17, 30)),
            "missed the reader",
            "l.gomez");

        Assert.Equal(1L, await ScalarAsync(portal,
            "SELECT count(*) FROM clocking_record WHERE ad_user_id = 'a.ramirez' AND source = 'HrInsertion' " +
            "AND reason = 'missed the reader' AND recorded_by = 'l.gomez'"));
        Assert.Equal(1L, await ScalarAsync(portal,
            "SELECT count(*) FROM audit_record WHERE audited_type = 'Clocking' AND action = 'Insert' " +
            "AND actor_ad_user_id = 'l.gomez' AND reason = 'missed the reader'"));
    }

    [Fact]
    public async Task An_audit_row_that_cannot_be_written_rolls_the_correction_back()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var clock = new FixedClock(new DateTimeOffset(2026, 6, 23, 8, 0, 0, TimeSpan.Zero));
        var (service, portal, _) = Build(connectionString, clock, new RecordingAuditedWrite { Fail = true });

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CorrectAsync(
            "m.torres",
            June22,
            new CorrectedTimes(new TimeOnly(8, 2), new TimeOnly(17, 3)),
            "forgot to clock out",
            "l.gomez"));

        Assert.Equal(0L, await ScalarAsync(portal, "SELECT count(*) FROM clocking_record"));
        Assert.Equal(0L, await ScalarAsync(portal, "SELECT count(*) FROM audit_record"));
    }
}
