namespace CubaCorpPortal.Platform;

/// <summary>
/// The half of the month boundary ICorporateClock answers in UTC: 00:00 on the first
/// day to 23:59:59 on the last day of the month, Europe/Madrid (CON-004, FR-005).
/// </summary>
public readonly record struct DateRange(DateTimeOffset FromUtc, DateTimeOffset ToUtc);
