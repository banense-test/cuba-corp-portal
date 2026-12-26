namespace CubaCorpPortal.Platform;

/// <summary>
/// CLS-032 CorporateClock. The one owner of UTC-now and of the Europe/Madrid month
/// boundary (CON-004).
/// </summary>
public sealed class CorporateClock : ICorporateClock
{
    private static readonly TimeZoneInfo Madrid = ResolveMadrid();

    private static TimeZoneInfo ResolveMadrid()
    {
        foreach (var id in new[] { "Europe/Madrid", "Romance Standard Time" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        throw new InvalidOperationException(
            "The Europe/Madrid time zone is not available on this host (CON-004).");
    }

    public DateTimeOffset UtcNow() => DateTimeOffset.UtcNow;

    public DateOnly TodayInMadrid()
        => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Madrid));

    public DateRange MonthBoundary(YearMonth month)
    {
        var first = month.FirstDay;
        var last = month.LastDay;

        return new DateRange(
            ToUtc(first.ToDateTime(TimeOnly.MinValue), first),
            ToUtc(last.ToDateTime(new TimeOnly(23, 59, 59)), last));
    }

    public DateTimeOffset ToUtc(DateTime local, DateOnly date)
    {
        var wallClock = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.FromDateTime(local)), DateTimeKind.Unspecified);
        var offset = Madrid.GetUtcOffset(wallClock);
        return new DateTimeOffset(wallClock, offset).ToUniversalTime();
    }

    public DateTime ToLocal(DateTimeOffset instant)
        => TimeZoneInfo.ConvertTime(instant, Madrid).DateTime;
}
