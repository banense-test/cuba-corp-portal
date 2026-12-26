using CubaCorpPortal.Audit;
using CubaCorpPortal.Clocking;
using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>
/// UC-001 and UC-004 against CLS-019 ClockingService: the idempotent press (R003), the
/// shape of the clocking day (CON-006) and the appended, audited correction (CON-010, R005).
/// </summary>
public class ClockingServiceTests
{
    private static readonly DateOnly June22 = new(2026, 6, 22);

    private static (ClockingService Service, FakeClockingDayStore Store, RecordingAuditedWrite Audit, FixedClock Clock, PassThroughPortalStore Portal)
        Build(DateTimeOffset? now = null)
    {
        var store = new FakeClockingDayStore();
        var audit = new RecordingAuditedWrite();
        var clock = new FixedClock(now ?? new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero));
        var portal = new PassThroughPortalStore();
        var service = new ClockingService(store, audit, clock, portal);
        return (service, store, audit, clock, portal);
    }

    [Fact]
    public async Task First_press_opens_the_day_at_the_server_time()
    {
        var (service, store, _, _, _) = Build(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero));

        var status = await service.PressAsync("m.torres", Guid.NewGuid());

        Assert.Equal(DayState.Open, status.State);
        Assert.Equal(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), status.ClockInUtc);
        Assert.Null(status.ClockOutUtc);
        Assert.Equal(June22, status.WorkDate);
        Assert.Single(store.Records);
    }

    [Fact]
    public async Task Second_press_on_the_same_day_closes_the_pair()
    {
        var (service, store, _, clock, _) = Build();

        await service.PressAsync("m.torres", Guid.NewGuid());
        clock.Now = new DateTimeOffset(2026, 6, 22, 15, 3, 0, TimeSpan.Zero);
        var status = await service.PressAsync("m.torres", Guid.NewGuid());

        Assert.Equal(DayState.Complete, status.State);
        Assert.Equal(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), status.ClockInUtc);
        Assert.Equal(new DateTimeOffset(2026, 6, 22, 15, 3, 0, TimeSpan.Zero), status.ClockOutUtc);
        Assert.Equal(2, store.Records.Count);
    }

    [Fact]
    public async Task A_replayed_press_records_one_row_only()
    {
        var (service, store, _, _, _) = Build();
        var pressId = Guid.NewGuid();

        var first = await service.PressAsync("m.torres", pressId);
        var replay = await service.PressAsync("m.torres", pressId);

        Assert.Single(store.Records);
        Assert.Equal(DayState.Open, first.State);
        Assert.Equal(DayState.Open, replay.State);
        Assert.Equal(first.ClockInUtc, replay.ClockInUtc);
    }

    [Fact]
    public async Task A_press_on_a_complete_day_is_refused()
    {
        var (service, store, _, _, _) = Build();

        await service.PressAsync("m.torres", Guid.NewGuid());
        await service.PressAsync("m.torres", Guid.NewGuid());

        await Assert.ThrowsAsync<ClockingDayCompleteException>(
            () => service.PressAsync("m.torres", Guid.NewGuid()));
        Assert.Equal(2, store.Records.Count);
    }

    [Fact]
    public async Task An_empty_press_identifier_is_refused()
    {
        var (service, _, _, _, _) = Build();
        await Assert.ThrowsAsync<ArgumentException>(() => service.PressAsync("m.torres", Guid.Empty));
    }

    [Fact]
    public async Task A_press_runs_inside_one_transaction()
    {
        var (service, _, _, _, portal) = Build();

        await service.PressAsync("m.torres", Guid.NewGuid());

        Assert.Equal(1, portal.TransactionsOpened);
        Assert.Equal(new[] { "commit" }, portal.Log);
    }

    [Fact]
    public async Task A_correction_appends_a_row_and_its_audit_row()
    {
        var (service, store, audit, clock, _) = Build();
        await service.PressAsync("m.torres", Guid.NewGuid());
        clock.Now = new DateTimeOffset(2026, 6, 23, 8, 0, 0, TimeSpan.Zero);

        var status = await service.CorrectAsync(
            "m.torres",
            June22,
            new CorrectedTimes(new TimeOnly(8, 2), new TimeOnly(17, 3)),
            "forgot to clock out",
            "l.gomez");

        Assert.Equal(DayState.Complete, status.State);
        Assert.True(status.IsCorrected);
        Assert.Equal(2, store.Records.Count);
        Assert.Equal(ClockingSource.Employee, store.Records[0].Source);
        Assert.Equal(ClockingSource.HrCorrection, store.Records[1].Source);

        var entry = Assert.Single(audit.Entries);
        Assert.Equal(AuditedType.Clocking, entry.AuditedType);
        Assert.Equal(AuditAction.Correct, entry.Action);
        Assert.Equal("l.gomez", entry.ActorAdUserId);
        Assert.Equal("forgot to clock out", entry.Reason);
        Assert.Equal("08:02-", entry.PreviousValue);
    }

    [Fact]
    public async Task A_correction_whose_audit_row_cannot_be_written_rolls_the_transaction_back()
    {
        var store = new FakeClockingDayStore();
        var audit = new RecordingAuditedWrite { Fail = true };
        var clock = new FixedClock(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero));
        var portal = new PassThroughPortalStore();
        var service = new ClockingService(store, audit, clock, portal);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CorrectAsync(
            "m.torres", June22, new CorrectedTimes(new TimeOnly(8, 2), new TimeOnly(17, 3)), "forgot to clock out", "l.gomez"));

        Assert.Equal(1, portal.TransactionsOpened);
        Assert.Equal(new[] { "rollback" }, portal.Log);
    }

    [Fact]
    public async Task A_correction_without_a_reason_is_refused_before_any_write()
    {
        var (service, store, audit, _, portal) = Build();

        await Assert.ThrowsAsync<ReasonRequiredException>(() => service.CorrectAsync(
            "m.torres", June22, new CorrectedTimes(new TimeOnly(8, 2), null), "  ", "l.gomez"));

        Assert.Empty(store.Records);
        Assert.Empty(audit.Entries);
        Assert.Equal(0, portal.TransactionsOpened);
    }

    [Fact]
    public async Task Times_that_would_cross_midnight_are_refused()
    {
        var (service, store, _, _, _) = Build();

        await Assert.ThrowsAsync<DayShapeInvalidException>(() => service.CorrectAsync(
            "m.torres", June22, new CorrectedTimes(new TimeOnly(22, 0), new TimeOnly(6, 0)), "night shift", "l.gomez"));

        Assert.Empty(store.Records);
    }

    [Fact]
    public async Task An_insertion_on_a_day_with_no_record_writes_the_insert_audit_action()
    {
        var (service, store, audit, _, _) = Build();

        var status = await service.CorrectAsync(
            "a.ramirez", June22, new CorrectedTimes(new TimeOnly(9, 0), new TimeOnly(17, 30)), "missed the reader", "l.gomez");

        Assert.Equal(DayState.Complete, status.State);
        Assert.Equal(ClockingSource.HrInsertion, store.Records[0].Source);
        var entry = Assert.Single(audit.Entries);
        Assert.Equal(AuditAction.Insert, entry.Action);
        Assert.Null(entry.PreviousValue);
    }

    [Fact]
    public async Task Own_month_returns_one_day_per_date_that_has_a_clocking()
    {
        var (service, _, _, _, _) = Build();
        await service.PressAsync("m.torres", Guid.NewGuid());
        await service.PressAsync("m.torres", Guid.NewGuid());
        await service.PressAsync("a.ramirez", Guid.NewGuid());

        var days = await service.OwnMonthAsync("m.torres", new YearMonth(2026, 6));

        var day = Assert.Single(days);
        Assert.Equal(June22, day.WorkDate);
        Assert.Equal(DayState.Complete, day.State);
    }
}
