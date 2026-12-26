using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>CON-004: UTC at the store, Europe/Madrid at display and at the month boundary.</summary>
public class CorporateClockTests
{
    [Fact]
    public void The_month_boundary_is_midnight_to_last_second_in_Madrid()
    {
        var clock = new CorporateClock();
        var range = clock.MonthBoundary(new YearMonth(2026, 6));

        // June is CEST (UTC+2): 00:00 on 1 June is 22:00 UTC on 31 May.
        Assert.Equal(new DateTimeOffset(2026, 5, 31, 22, 0, 0, TimeSpan.Zero), range.FromUtc);
        Assert.Equal(new DateTimeOffset(2026, 6, 30, 21, 59, 59, TimeSpan.Zero), range.ToUtc);
    }

    [Fact]
    public void A_winter_month_boundary_uses_the_standard_offset()
    {
        var clock = new CorporateClock();
        var range = clock.MonthBoundary(new YearMonth(2026, 1));

        Assert.Equal(new DateTimeOffset(2025, 12, 31, 23, 0, 0, TimeSpan.Zero), range.FromUtc);
        Assert.Equal(new DateTimeOffset(2026, 1, 31, 22, 59, 59, TimeSpan.Zero), range.ToUtc);
    }

    [Fact]
    public void An_instant_is_shown_in_Madrid_local_time()
    {
        var clock = new CorporateClock();
        var local = clock.ToLocal(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero));

        Assert.Equal(new DateTime(2026, 6, 22, 8, 2, 0), local);
    }

    [Fact]
    public void A_local_time_on_a_date_converts_back_to_the_same_utc_instant()
    {
        var clock = new CorporateClock();
        var utc = clock.ToUtc(new DateTime(2026, 6, 22, 8, 2, 0), new DateOnly(2026, 6, 22));

        Assert.Equal(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), utc);
    }

    [Fact]
    public void Today_is_the_Madrid_calendar_date_of_the_instant()
    {
        // 22:30 UTC on 22 June is 00:30 on 23 June in Madrid.
        var clock = new FixedClock(new DateTimeOffset(2026, 6, 22, 22, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2026, 6, 23), clock.TodayInMadrid());
    }
}
