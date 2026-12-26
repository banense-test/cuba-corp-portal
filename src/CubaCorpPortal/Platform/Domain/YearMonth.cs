namespace CubaCorpPortal.Platform;

/// <summary>
/// A calendar month in Europe/Madrid. CON-004: one corporate clock, one timezone.
/// The month boundary of FR-005 is a boundary of this type, not of a DateTime.
/// </summary>
public readonly record struct YearMonth
{
    public int Year { get; }
    public int Month { get; }

    public YearMonth(int year, int month)
    {
        if (year is < 2000 or > 9999)
            throw new ArgumentOutOfRangeException(nameof(year), year, "Year is out of range.");
        if (month is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(month), month, "Month must be 1..12.");

        Year = year;
        Month = month;
    }

    public static YearMonth Of(DateOnly date) => new(date.Year, date.Month);

    public DateOnly FirstDay => new(Year, Month, 1);

    public DateOnly LastDay => FirstDay.AddMonths(1).AddDays(-1);

    public override string ToString() => $"{Year:D4}-{Month:D2}";
}
