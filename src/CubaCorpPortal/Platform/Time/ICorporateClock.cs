namespace CubaCorpPortal.Platform;

/// <summary>
/// INT-010 ICorporateClock (COMP-009). Every date and instant the portal stores or
/// displays comes through this contract: UTC at the store, Europe/Madrid at display
/// and at the export month boundary (CON-004). No class calls a date function or a
/// timezone conversion directly.
/// </summary>
public interface ICorporateClock
{
    DateTimeOffset UtcNow();

    DateOnly TodayInMadrid();

    DateRange MonthBoundary(YearMonth month);

    DateTimeOffset ToUtc(DateTime local, DateOnly date);

    DateTime ToLocal(DateTimeOffset instant);
}
