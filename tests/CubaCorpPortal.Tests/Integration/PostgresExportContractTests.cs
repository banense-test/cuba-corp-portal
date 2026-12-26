using CubaCorpPortal.Audit;
using CubaCorpPortal.Clocking;
using CubaCorpPortal.Directory;
using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests.Integration;

/// <summary>
/// R004 measured against PostgreSQL 18 (Implementation Model#F2): the FR-005 export contract -
/// the eight columns in order, the Europe/Madrid month boundary, HoursWorked from the recorded
/// instants, empty-not-zero for a missing clock-out and Corrected = Y where HR touched the day.
/// </summary>
public class PostgresExportContractTests
{
    private sealed record Wired(ClockingService Clocking, ICategoryLink Categories, IMonthReport Report,
        FakePersonLookup People, FixedClock Clock);

    private static Wired Build(string connectionString)
    {
        var clock = new FixedClock(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero));
        var portal = new PortalDataStore(connectionString);
        var dayStore = new ClockingDayStore(portal);
        var audit = new AuditedWriteService(new AuditStore(portal));
        var categories = new CategoryLinkStore(new CategoryLinkRepository(portal), audit, clock, portal);
        var people = new FakePersonLookup();
        people.Names["m.torres"] = "Miguel Torres";
        people.Names["a.ramirez"] = "Ana Ramirez";
        people.Names["j.silva"] = "Jorge Silva";

        return new Wired(
            new ClockingService(dayStore, audit, clock, portal),
            categories,
            new MonthReportService(dayStore, categories, people, clock),
            people,
            clock);
    }

    [Fact]
    public async Task The_FR_005_export_contract_holds_against_postgresql()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        // m.torres: 08:02 and 17:03 Europe/Madrid on 2026-06-22, the pair completed.
        await w.Clocking.PressAsync("m.torres", Guid.NewGuid());
        w.Clock.Now = new DateTimeOffset(2026, 6, 22, 15, 3, 0, TimeSpan.Zero);
        await w.Clocking.PressAsync("m.torres", Guid.NewGuid());

        // a.ramirez: 09:00 on 2026-06-23 with the clock-out missing; HR corrects the day.
        w.Clock.Now = new DateTimeOffset(2026, 6, 23, 7, 0, 0, TimeSpan.Zero);
        await w.Clocking.PressAsync("a.ramirez", Guid.NewGuid());
        w.Clock.Now = new DateTimeOffset(2026, 6, 24, 8, 0, 0, TimeSpan.Zero);
        await w.Clocking.CorrectAsync(
            "a.ramirez", new DateOnly(2026, 6, 23),
            new CorrectedTimes(new TimeOnly(9, 0), new TimeOnly(17, 30)), "forgot to clock out", "l.gomez");
        await w.Categories.AssignAsync("a.ramirez", WorkerCategory.Contractor, "l.gomez");

        // j.silva: 09:00 on 2026-06-25, the clock-out missing and never corrected.
        w.Clock.Now = new DateTimeOffset(2026, 6, 25, 7, 0, 0, TimeSpan.Zero);
        await w.Clocking.PressAsync("j.silva", Guid.NewGuid());

        // A clocking of 1 July belongs to July, not to the June export (CON-004).
        w.Clock.Now = new DateTimeOffset(2026, 7, 1, 7, 0, 0, TimeSpan.Zero);
        await w.Clocking.PressAsync("m.torres", Guid.NewGuid());

        var csv = await w.Report.ExportCsvAsync(new YearMonth(2026, 6));
        var lines = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                       .Select(line => line.TrimEnd('\r'))
                       .ToArray();

        Assert.Equal("EmployeeId,FullName,WorkerCategory,Date,ClockIn,ClockOut,HoursWorked,Corrected", lines[0]);
        Assert.Equal(4, lines.Length);
        Assert.All(lines.Skip(1).Select(line => line.Split(',')), cells => Assert.Equal(8, cells.Length));

        // One row per employee per day that holds a clocking, ordered by date then employee.
        Assert.Equal("m.torres,Miguel Torres,,2026-06-22,08:02,17:03,9.02,N", lines[1]);
        Assert.Equal("a.ramirez,Ana Ramirez,Contractor,2026-06-23,09:00,17:30,8.50,Y", lines[2]);

        // A missing clock-out exports ClockOut and HoursWorked EMPTY - never a zero.
        Assert.Equal("j.silva,Jorge Silva,,2026-06-25,09:00,,,N", lines[3]);
        Assert.DoesNotContain("2026-07-01", csv);
    }

    [Fact]
    public async Task The_month_boundary_is_the_Europe_Madrid_calendar_month()
    {
        var connectionString = await PostgresTestDatabase.PrepareAsync();
        var w = Build(connectionString);

        var june = await w.Report.MonthAsync(new YearMonth(2026, 6));
        Assert.Equal(new DateTimeOffset(2026, 5, 31, 22, 0, 0, TimeSpan.Zero), june.FromUtc);
        Assert.Equal(new DateTimeOffset(2026, 6, 30, 21, 59, 59, TimeSpan.Zero), june.ToUtc);

        var july = await w.Report.MonthAsync(new YearMonth(2026, 7));
        Assert.Equal(new DateTimeOffset(2026, 6, 30, 22, 0, 0, TimeSpan.Zero), july.FromUtc);
    }
}
