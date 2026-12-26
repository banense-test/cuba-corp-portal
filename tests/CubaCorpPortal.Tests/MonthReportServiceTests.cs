using CubaCorpPortal.Clocking;
using CubaCorpPortal.Directory;
using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>
/// UC-003 against CLS-023 MonthReportService: the eight-column FR-005 contract (R004),
/// the Europe/Madrid month boundary and the empty-not-zero rule for a missing clock-out.
/// </summary>
public class MonthReportServiceTests
{
    private static readonly DateOnly June22 = new(2026, 6, 22);
    private static readonly DateOnly June19 = new(2026, 6, 19);

    private static (MonthReportService Service, FakeClockingDayStore Store, FakeCategoryLink Categories, FakePersonLookup People)
        Build()
    {
        var store = new FakeClockingDayStore();
        var categories = new FakeCategoryLink();
        var people = new FakePersonLookup();
        people.Names["m.torres"] = "Miguel Torres";
        people.Names["a.ramirez"] = "Ana Ramirez";
        categories.Seed("m.torres", WorkerCategory.FullTime);
        var service = new MonthReportService(store, categories, people, new CorporateClock());
        return (service, store, categories, people);
    }

    private static async Task SeedPair(
        FakeClockingDayStore store,
        string adUserId,
        DateOnly workDate,
        DateTimeOffset inUtc,
        DateTimeOffset? outUtc,
        ClockingSource source = ClockingSource.Employee)
        => await store.AppendAsync(new ClockingRecord
        {
            ClockingId = Guid.NewGuid(),
            AdUserId = adUserId,
            WorkDate = workDate,
            PressId = source == ClockingSource.Employee ? Guid.NewGuid() : null,
            ClockInUtc = inUtc,
            ClockOutUtc = outUtc,
            Source = source,
            RecordedBy = source == ClockingSource.Employee ? adUserId : "l.gomez",
            RecordedAtUtc = inUtc,
            Reason = source == ClockingSource.Employee ? null : "hr fix"
        });

    [Fact]
    public void The_csv_carries_the_eight_columns_in_the_FR005_order()
    {
        Assert.Equal(
            new[] { "EmployeeId", "FullName", "WorkerCategory", "Date", "ClockIn", "ClockOut", "HoursWorked", "Corrected" },
            MonthReportService.Columns);
    }

    [Fact]
    public async Task The_export_states_the_header_and_one_row_per_employee_per_day()
    {
        var (service, store, _, _) = Build();
        await SeedPair(store, "m.torres", June22, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), new DateTimeOffset(2026, 6, 22, 15, 3, 0, TimeSpan.Zero));
        await SeedPair(store, "a.ramirez", June19, new DateTimeOffset(2026, 6, 19, 7, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 6, 19, 15, 30, 0, TimeSpan.Zero));

        var csv = await service.ExportCsvAsync(new YearMonth(2026, 6));
        var lines = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        Assert.Equal("EmployeeId,FullName,WorkerCategory,Date,ClockIn,ClockOut,HoursWorked,Corrected", lines[0]);
        Assert.Equal(3, lines.Length);
        Assert.Equal("a.ramirez,Ana Ramirez,,2026-06-19,09:00,17:30,8.50,N", lines[1]);
        Assert.Equal("m.torres,Miguel Torres,Full-time,2026-06-22,08:02,17:03,9.02,N", lines[2]);
    }

    [Fact]
    public async Task A_missing_clock_out_exports_empty_and_never_zero()
    {
        var (service, store, _, _) = Build();
        await SeedPair(store, "m.torres", June22, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), null);

        var csv = await service.ExportCsvAsync(new YearMonth(2026, 6));
        var row = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[1];

        Assert.Equal("m.torres,Miguel Torres,Full-time,2026-06-22,08:02,,,N", row);
        Assert.DoesNotContain(",0.00,", row);
    }

    [Fact]
    public async Task Hours_worked_comes_from_the_recorded_instants_not_the_rounded_minutes()
    {
        var (service, store, _, _) = Build();
        // 08:02:30 to 17:03:00 local: 9h 0m 30s = 9.01, while the rounded display reads 08:02-17:03.
        await SeedPair(store, "m.torres", June22,
            new DateTimeOffset(2026, 6, 22, 6, 2, 30, TimeSpan.Zero),
            new DateTimeOffset(2026, 6, 22, 15, 3, 0, TimeSpan.Zero));

        var report = await service.MonthAsync(new YearMonth(2026, 6));
        var row = Assert.Single(report.Rows);

        Assert.Equal("08:02", row.ClockIn);
        Assert.Equal("17:03", row.ClockOut);
        Assert.Equal("9.01", row.HoursWorked);
    }

    [Fact]
    public async Task A_day_HR_touched_is_marked_Corrected_Y_and_the_last_appended_row_stands()
    {
        var (service, store, _, _) = Build();
        await SeedPair(store, "m.torres", June22, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), null);
        await SeedPair(store, "m.torres", June22, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 6, 22, 15, 0, 0, TimeSpan.Zero), ClockingSource.HrCorrection);

        var report = await service.MonthAsync(new YearMonth(2026, 6));
        var row = Assert.Single(report.Rows);

        Assert.Equal("Y", row.Corrected);
        Assert.Equal("08:02", row.ClockIn);
        Assert.Equal("17:00", row.ClockOut);
    }

    [Fact]
    public async Task A_worker_with_no_category_exports_the_column_blank()
    {
        var (service, store, _, _) = Build();
        await SeedPair(store, "a.ramirez", June22, new DateTimeOffset(2026, 6, 22, 7, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 6, 22, 15, 30, 0, TimeSpan.Zero));

        var report = await service.MonthAsync(new YearMonth(2026, 6));
        var row = Assert.Single(report.Rows);

        Assert.Equal(string.Empty, row.WorkerCategory);
    }

    [Fact]
    public async Task The_report_carries_the_Madrid_month_boundary_of_the_month_asked()
    {
        var (service, _, _, _) = Build();

        var report = await service.MonthAsync(new YearMonth(2026, 6));

        Assert.Equal(new DateTimeOffset(2026, 5, 31, 22, 0, 0, TimeSpan.Zero), report.FromUtc);
        Assert.Equal(new DateTimeOffset(2026, 6, 30, 21, 59, 59, TimeSpan.Zero), report.ToUtc);
    }

    [Fact]
    public async Task The_report_lists_only_the_month_asked_and_a_day_with_no_clocking_produces_no_row()
    {
        var (service, store, _, _) = Build();
        await SeedPair(store, "m.torres", June22, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), new DateTimeOffset(2026, 6, 22, 15, 3, 0, TimeSpan.Zero));
        await SeedPair(store, "m.torres", new DateOnly(2026, 7, 1), new DateTimeOffset(2026, 7, 1, 6, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 7, 1, 15, 0, 0, TimeSpan.Zero));

        var june = await service.MonthAsync(new YearMonth(2026, 6));

        Assert.Single(june.Rows);
        Assert.Equal("2026-06-22", june.Rows[0].Date);
    }

    [Fact]
    public async Task An_unreachable_directory_refuses_the_export_but_the_month_view_still_renders()
    {
        var (service, store, _, people) = Build();
        await SeedPair(store, "m.torres", June22, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), new DateTimeOffset(2026, 6, 22, 15, 3, 0, TimeSpan.Zero));
        people.Unavailable = true;

        await Assert.ThrowsAsync<DirectoryUnavailableException>(() => service.ExportCsvAsync(new YearMonth(2026, 6)));

        var report = await service.MonthAsync(new YearMonth(2026, 6));
        Assert.Single(report.Rows);
        Assert.Equal(string.Empty, report.Rows[0].FullName);
    }
}
