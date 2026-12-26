using System.Globalization;
using System.Text;
using CubaCorpPortal.Directory;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Clocking;

/// <summary>
/// CLS-023 MonthReportService - builds the month report and the CSV export.
/// One query for the month, one for the categories, one LDAP name resolution per export
/// (NFR-002). HoursWorked comes from the recorded instants, not from the minute-rounded
/// display values (FR-005).
/// </summary>
public sealed class MonthReportService : IMonthReport
{
    /// <summary>The eight FR-005 columns, in this order.</summary>
    public static readonly string[] Columns =
    {
        "EmployeeId", "FullName", "WorkerCategory", "Date",
        "ClockIn", "ClockOut", "HoursWorked", "Corrected"
    };

    private readonly IClockingDayStore _store;
    private readonly ICategoryLink _categories;
    private readonly IPersonLookup _people;
    private readonly ICorporateClock _clock;

    public MonthReportService(
        IClockingDayStore store,
        ICategoryLink categories,
        IPersonLookup people,
        ICorporateClock clock)
    {
        _store = store;
        _categories = categories;
        _people = people;
        _clock = clock;
    }

    public async Task<MonthReport> MonthAsync(YearMonth month, CancellationToken ct = default)
    {
        var boundary = _clock.MonthBoundary(month);
        var records = await _store.LoadMonthAsync(month.FirstDay, month.LastDay, ct).ConfigureAwait(false);
        var days = GroupDays(records);

        var ids = days.Select(d => d.AdUserId).Distinct(StringComparer.Ordinal).ToList();
        var categories = await _categories.ForUserIdsAsync(ids, ct).ConfigureAwait(false);
        var names = await ResolveNamesOrEmptyAsync(ids, ct).ConfigureAwait(false);

        var rows = days
            .OrderBy(d => d.WorkDate)
            .ThenBy(d => d.AdUserId, StringComparer.Ordinal)
            .Select(day => BuildRow(day, names, categories))
            .ToList();

        return new MonthReport
        {
            Month = month,
            FromUtc = boundary.FromUtc,
            ToUtc = boundary.ToUtc,
            Rows = rows
        };
    }

    public async Task<string> ExportCsvAsync(YearMonth month, CancellationToken ct = default)
    {
        var records = await _store.LoadMonthAsync(month.FirstDay, month.LastDay, ct).ConfigureAwait(false);
        var days = GroupDays(records);

        var ids = days.Select(d => d.AdUserId).Distinct(StringComparer.Ordinal).ToList();
        var categories = await _categories.ForUserIdsAsync(ids, ct).ConfigureAwait(false);

        // CON-002, UC-003 A3: the names come from one live LDAP query; there is no local
        // copy to fall back on, so a directory that does not answer refuses the export.
        var names = await _people.ResolveNamesAsync(ids, ct).ConfigureAwait(false);

        var builder = new StringBuilder();
        builder.AppendLine(string.Join(',', Columns));

        foreach (var day in days.OrderBy(d => d.WorkDate).ThenBy(d => d.AdUserId, StringComparer.Ordinal))
            builder.AppendLine(string.Join(',', BuildRow(day, names, categories).Cells.Select(Escape)));

        return builder.ToString();
    }

    private sealed record DayGroup(string AdUserId, DateOnly WorkDate, IReadOnlyList<ClockingRecord> Records)
    {
        public ClockingRecord Effective => Records[^1];

        public bool IsCorrected => Records.Any(r => r.Source != ClockingSource.Employee);
    }

    private static List<DayGroup> GroupDays(IReadOnlyList<ClockingRecord> records)
        => records
            .GroupBy(r => (r.AdUserId, r.WorkDate))
            .Select(g => new DayGroup(
                g.Key.AdUserId,
                g.Key.WorkDate,
                g.OrderBy(r => r.AppendSeq).ToList()))
            .ToList();

    private async Task<IReadOnlyDictionary<string, string>> ResolveNamesOrEmptyAsync(
        IReadOnlyCollection<string> ids,
        CancellationToken ct)
    {
        if (ids.Count == 0)
            return new Dictionary<string, string>(StringComparer.Ordinal);

        try
        {
            return await _people.ResolveNamesAsync(ids, ct).ConfigureAwait(false);
        }
        catch (DirectoryUnavailableException)
        {
            return new Dictionary<string, string>(StringComparer.Ordinal);
        }
    }

    private ReportRow BuildRow(
        DayGroup day,
        IReadOnlyDictionary<string, string> names,
        IReadOnlyDictionary<string, WorkerCategory> categories)
    {
        var effective = day.Effective;
        var clockInLocal = _clock.ToLocal(effective.ClockInUtc);

        string clockOut = string.Empty;
        string hours = string.Empty;

        if (effective.ClockOutUtc is not null)
        {
            var clockOutLocal = _clock.ToLocal(effective.ClockOutUtc.Value);
            clockOut = clockOutLocal.ToString("HH:mm", CultureInfo.InvariantCulture);

            // FR-005: decimal hours with two decimals, computed from the recorded times
            // - not from the minute-rounded values shown above.
            var span = effective.ClockOutUtc.Value - effective.ClockInUtc;
            hours = span.TotalHours.ToString("0.00", CultureInfo.InvariantCulture);
        }

        return new ReportRow
        {
            EmployeeId = day.AdUserId,
            FullName = names.TryGetValue(day.AdUserId, out var name) ? name : string.Empty,
            WorkerCategory = categories.TryGetValue(day.AdUserId, out var category) ? WorkerCategoryText.ToText(category) : string.Empty,
            Date = day.WorkDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ClockIn = clockInLocal.ToString("HH:mm", CultureInfo.InvariantCulture),
            ClockOut = clockOut,
            HoursWorked = hours,
            Corrected = day.IsCorrected ? "Y" : "N"
        };
    }

    private static string Escape(string value)
    {
        if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0)
            return value;

        return "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }
}
