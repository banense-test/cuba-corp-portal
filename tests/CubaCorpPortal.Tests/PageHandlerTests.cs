using CubaCorpPortal.Clocking;
using CubaCorpPortal.Directory;
using CubaCorpPortal.News;
using CubaCorpPortal.Pages;
using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>
/// The Razor Pages layer - the product's actual entry points (CLS-001 .. CLS-006,
/// Implementation Model#F2). Every HR page handler is asserted for an employee against the
/// CON-011 guard the page model holds, and the clocking card is asserted to carry the
/// client's press key to IClockDay.PressAsync (Implementation Model#F8, R003).
/// </summary>
public class PageHandlerTests
{
    private static readonly FixedClock Clock = new(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero));

    private sealed class Wiring
    {
        public required ISessionIdentity Session { get; init; }
        public required FakeClockingDayStore DayStore { get; init; }
        public required RecordingAuditedWrite Audit { get; init; }
        public required FakeNewsStore NewsStore { get; init; }
        public required FakeCategoryLink Categories { get; init; }
        public required FakePersonLookup People { get; init; }
        public required IClockDay ClockDay { get; init; }
        public required IMonthReport MonthReport { get; init; }

        public INewsFeed Feed => new NewsFeedService(NewsStore);

        public INewsEditorial Editorial =>
            new NewsEditorialService(NewsStore, Audit, Clock, new PassThroughPortalStore());

        public IndexModel Home() => new(Session, ClockDay, Feed, Clock);

        public ClockingModel History() => new(Session, ClockDay, MonthReport, Clock);

        public ReportModel Report() => new(Session, MonthReport, ClockDay, Clock);

        public NewsModel News() => new(Session, Feed, Editorial, People);

        public DirectoryModel Directory() => new(Session, People, Categories);

        public PublishNewsModel Publish() => new(Session, Editorial, Feed, Clock);
    }

    private static Wiring Build(ISessionIdentity session)
    {
        var dayStore = new FakeClockingDayStore();
        var audit = new RecordingAuditedWrite();
        var portal = new PassThroughPortalStore();
        var newsStore = new FakeNewsStore();
        var categories = new FakeCategoryLink();
        var people = new FakePersonLookup();

        return new Wiring
        {
            Session = session,
            DayStore = dayStore,
            Audit = audit,
            NewsStore = newsStore,
            Categories = categories,
            People = people,
            ClockDay = new ClockingService(dayStore, audit, Clock, portal),
            MonthReport = new MonthReportService(dayStore, categories, people, Clock)
        };
    }

    private static StubSessionIdentity Employee() => new("m.torres", isHr: false);

    private static StubSessionIdentity Hr() => new("l.gomez", isHr: true);

    // ------------------------------------------- Implementation Model#F8, R003: the press key

    [Fact]
    public async Task The_clocking_card_posts_the_client_press_key_and_a_replay_writes_one_row()
    {
        var w = Build(Employee());
        var pressId = Guid.NewGuid();

        var first = await w.Home().OnPostPressAsync(pressId, default);
        var replay = await w.Home().OnPostPressAsync(pressId, default);

        Assert.IsType<RedirectToPageResult>(first);
        Assert.IsType<RedirectToPageResult>(replay);
        var record = Assert.Single(w.DayStore.Records);
        Assert.Equal(pressId, record.PressId);
    }

    [Fact]
    public async Task A_press_with_no_press_key_is_refused_and_nothing_is_written()
    {
        var w = Build(Employee());
        var page = w.Home();

        await page.OnPostPressAsync(Guid.Empty, default);

        Assert.Empty(w.DayStore.Records);
        Assert.NotNull(page.Message);
    }

    [Fact]
    public async Task A_press_on_a_complete_day_is_refused_by_the_page_and_writes_no_row()
    {
        var w = Build(Employee());

        await w.Home().OnPostPressAsync(Guid.NewGuid(), default);
        await w.Home().OnPostPressAsync(Guid.NewGuid(), default);
        var third = w.Home();
        await third.OnPostPressAsync(Guid.NewGuid(), default);

        Assert.Equal(2, w.DayStore.Records.Count);
        Assert.NotNull(third.Message);
    }

    // ------------------------------------------- CON-011: the HR guard of every page handler

    [Fact]
    public async Task An_employee_cannot_export_the_report_from_the_clocking_history_page()
    {
        var w = Build(Employee());

        Assert.IsType<ForbidResult>(await w.History().OnGetExportAsync(default));
    }

    [Fact]
    public async Task An_HR_export_from_the_clocking_history_page_returns_the_FR_005_csv()
    {
        var w = Build(Hr());

        var file = Assert.IsType<FileContentResult>(await w.History().OnGetExportAsync(default));

        Assert.Equal("text/csv", file.ContentType);
        Assert.StartsWith(
            "EmployeeId,FullName,WorkerCategory,Date,ClockIn,ClockOut,HoursWorked,Corrected",
            System.Text.Encoding.UTF8.GetString(file.FileContents));
    }

    [Fact]
    public async Task An_employee_cannot_open_the_report_export_it_or_correct_a_day()
    {
        var w = Build(Employee());

        Assert.IsType<ForbidResult>(await w.Report().OnGetAsync(2026, 6, null, null, default));
        Assert.IsType<ForbidResult>(await w.Report().OnGetExportAsync(2026, 6, default));
        Assert.IsType<ForbidResult>(await w.Report().OnPostCorrectAsync(default));

        Assert.Empty(w.DayStore.Records);
        Assert.Empty(w.Audit.Entries);
    }

    [Fact]
    public async Task An_employee_cannot_unpublish_or_feature_news_from_the_news_page()
    {
        var w = Build(Employee());

        Assert.IsType<ForbidResult>(await w.News().OnPostUnpublishAsync(Guid.NewGuid(), default));
        Assert.IsType<ForbidResult>(await w.News().OnPostFeatureAsync(Guid.NewGuid(), true, default));

        Assert.Empty(w.NewsStore.Items);
        Assert.Empty(w.Audit.Entries);
    }

    [Fact]
    public async Task An_employee_cannot_set_or_clear_a_worker_category_from_the_directory_page()
    {
        var w = Build(Employee());

        Assert.IsType<ForbidResult>(await w.Directory().OnPostSetCategoryAsync("a.ramirez", "Contractor", default));
        Assert.IsType<ForbidResult>(await w.Directory().OnPostSetCategoryAsync("a.ramirez", null, default));

        Assert.Empty(w.Categories.Audits);
    }

    [Fact]
    public async Task An_employee_cannot_open_or_post_the_publish_news_page()
    {
        var w = Build(Employee());

        Assert.IsType<ForbidResult>(await w.Publish().OnGetAsync(null, default));
        Assert.IsType<ForbidResult>(await w.Publish().OnPostAsync(null, default));

        Assert.Empty(w.NewsStore.Items);
        Assert.Empty(w.Audit.Entries);
    }

    // ------------------------------------------- the HR paths of those same page handlers

    [Fact]
    public async Task An_HR_correction_from_the_report_page_appends_and_is_audited()
    {
        var w = Build(Hr());
        var page = w.Report();
        page.AdUserId = "a.ramirez";
        page.WorkDate = new DateOnly(2026, 6, 22);
        page.ClockIn = new TimeOnly(9, 0);
        page.ClockOut = new TimeOnly(17, 30);
        page.Reason = "missed the reader";

        var result = await page.OnPostCorrectAsync(default);

        Assert.IsType<RedirectToPageResult>(result);
        var record = Assert.Single(w.DayStore.Records);
        Assert.Equal(ClockingSource.HrInsertion, record.Source);
        Assert.Equal("l.gomez", Assert.Single(w.Audit.Entries).ActorAdUserId);
    }

    [Fact]
    public async Task The_correct_day_control_opens_the_day_panel_prefilled_from_its_row()
    {
        var w = Build(Hr());
        await w.ClockDay.PressAsync("m.torres", Guid.NewGuid());

        var page = w.Report();
        var result = await page.OnGetAsync(2026, 6, "m.torres", "2026-06-22", default);

        Assert.IsType<PageResult>(result);
        Assert.NotNull(page.Panel);
        Assert.Equal("m.torres", page.Panel!.AdUserId);
        Assert.Equal(new DateOnly(2026, 6, 22), page.Panel.WorkDate);
        Assert.Equal("08:02", page.Panel.RecordedClockIn);
        Assert.Equal(string.Empty, page.Panel.RecordedClockOut);

        // The panel carries the employee and the work date of the row it opened from.
        Assert.Equal("m.torres", page.AdUserId);
        Assert.Equal(new DateOnly(2026, 6, 22), page.WorkDate);
        Assert.Equal(new TimeOnly(8, 2), page.ClockIn);
        Assert.Null(page.ClockOut);
    }

    [Fact]
    public async Task An_HR_category_change_from_the_directory_page_is_accepted_and_audited()
    {
        var w = Build(Hr());

        await w.Directory().OnPostSetCategoryAsync("a.ramirez", "Contractor", default);

        Assert.Equal("set:a.ramirez:Contractor:l.gomez", Assert.Single(w.Categories.Audits));
    }

    [Fact]
    public async Task An_HR_unpublish_from_the_news_page_writes_the_audit_row()
    {
        var w = Build(Hr());
        var editorial = w.Editorial;
        var item = await editorial.PublishAsync(
            new NewsDraft("Summer schedule", "Compressed hours.", new DateOnly(2026, 6, 20), NewsCategory.HR),
            featured: false, actorAdUserId: "l.gomez");

        var result = await w.News().OnPostUnpublishAsync(item.NewsItemId, default);

        Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal(NewsState.Unpublished, Assert.Single(w.NewsStore.Items).State);
        Assert.Contains(w.Audit.Entries, e => e.Action == CubaCorpPortal.Audit.AuditAction.Unpublish);
    }
}
