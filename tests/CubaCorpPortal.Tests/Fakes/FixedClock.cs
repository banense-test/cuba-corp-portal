using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Tests.Fakes;

/// <summary>A corporate clock held at one instant; the Madrid conversions are the real ones.</summary>
public sealed class FixedClock : ICorporateClock
{
    private readonly CorporateClock _inner = new();

    public FixedClock(DateTimeOffset now) => Now = now;

    public DateTimeOffset Now { get; set; }

    public DateTimeOffset UtcNow() => Now;

    public DateOnly TodayInMadrid() => DateOnly.FromDateTime(_inner.ToLocal(Now));

    public DateRange MonthBoundary(YearMonth month) => _inner.MonthBoundary(month);

    public DateTimeOffset ToUtc(DateTime local, DateOnly date) => _inner.ToUtc(local, date);

    public DateTime ToLocal(DateTimeOffset instant) => _inner.ToLocal(instant);
}
