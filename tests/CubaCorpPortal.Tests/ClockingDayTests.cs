using CubaCorpPortal.Platform;
using CubaCorpPortal.Clocking;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>CLS-020: the day state derived from the appended records (CON-006, CON-010).</summary>
public class ClockingDayTests
{
    private static readonly DateOnly Day = new(2026, 6, 22);

    private static ClockingRecord Record(long seq, DateTimeOffset inUtc, DateTimeOffset? outUtc, ClockingSource source = ClockingSource.Employee)
        => new()
        {
            ClockingId = Guid.NewGuid(),
            AppendSeq = seq,
            AdUserId = "m.torres",
            WorkDate = Day,
            PressId = source == ClockingSource.Employee ? Guid.NewGuid() : null,
            ClockInUtc = inUtc,
            ClockOutUtc = outUtc,
            Source = source,
            RecordedBy = "m.torres",
            RecordedAtUtc = inUtc
        };

    [Fact]
    public void A_day_with_no_record_is_None()
    {
        var day = new ClockingDay("m.torres", Day);
        Assert.Equal(DayState.None, day.State);
        Assert.Null(day.Effective);
        Assert.False(day.IsCorrected);
    }

    [Fact]
    public void A_record_without_a_clock_out_is_Open()
    {
        var day = new ClockingDay("m.torres", Day);
        day.Append(Record(1, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), null));

        Assert.Equal(DayState.Open, day.State);
        Assert.True(day.IsOpen);
    }

    [Fact]
    public void A_pair_is_Complete()
    {
        var day = new ClockingDay("m.torres", Day);
        day.Append(Record(1, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), null));
        day.Append(Record(2, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), new DateTimeOffset(2026, 6, 22, 15, 3, 0, TimeSpan.Zero)));

        Assert.Equal(DayState.Complete, day.State);
        Assert.True(day.IsComplete);
    }

    [Fact]
    public void The_last_appended_record_is_the_effective_one()
    {
        var day = new ClockingDay("m.torres", Day);
        var first = Record(1, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), null);
        var second = Record(2, new DateTimeOffset(2026, 6, 22, 6, 30, 0, TimeSpan.Zero), new DateTimeOffset(2026, 6, 22, 15, 3, 0, TimeSpan.Zero), ClockingSource.HrCorrection);
        day.Append(first);
        day.Append(second);

        Assert.Same(second, day.Effective);
        Assert.True(day.IsCorrected);
        Assert.Equal(2, day.Records.Count);
    }

    [Fact]
    public void The_day_knows_whether_it_holds_a_press_key()
    {
        var day = new ClockingDay("m.torres", Day);
        var pressId = Guid.NewGuid();
        day.Append(Record(1, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), null) with { PressId = pressId });

        Assert.True(day.HoldsPress(pressId));
        Assert.False(day.HoldsPress(Guid.NewGuid()));
    }
}
