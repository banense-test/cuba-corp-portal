using CubaCorpPortal.Audit;
using CubaCorpPortal.Clocking;
using CubaCorpPortal.Controllers;
using CubaCorpPortal.Directory;
using CubaCorpPortal.News;
using CubaCorpPortal.Platform;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>
/// The web entry points of COMP-001 - CLS-012 .. CLS-018. The whole of the two-level model of
/// CON-011 is the guard at these entry points, so each HR action is asserted here for an
/// employee and an unauthenticated request is asserted for a real SessionIdentityProvider.
/// </summary>
public class EntryPointTests
{
    private static readonly DateOnly June22 = new(2026, 6, 22);
    private static readonly FixedClock Clock = new(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero));

    private sealed class Wiring
    {
        public required FakeClockingDayStore DayStore { get; init; }
        public required RecordingAuditedWrite Audit { get; init; }
        public required PassThroughPortalStore Portal { get; init; }
        public required FakeNewsStore NewsStore { get; init; }
        public required FakeCategoryLink Categories { get; init; }
        public required FakePersonLookup People { get; init; }
        public required ClockingService Clocking { get; init; }
        public required ClockingService OwnMonth { get; init; }
        public required MonthReportService MonthReport { get; init; }
        public required NewsFeedService Feed { get; init; }
        public required NewsEditorialService Editorial { get; init; }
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
            DayStore = dayStore,
            Audit = audit,
            Portal = portal,
            NewsStore = newsStore,
            Categories = categories,
            People = people,
            Clocking = new ClockingService(dayStore, audit, Clock, portal),
            OwnMonth = new ClockingService(dayStore, audit, Clock, portal),
            MonthReport = new MonthReportService(dayStore, categories, people, Clock),
            Feed = new NewsFeedService(newsStore, categories),
            Editorial = new NewsEditorialService(newsStore, audit, Clock, portal)
        };
    }

    private static NewsDraft Draft() =>
        new("New summer schedule", "Compressed hours 7:00-15:00 Monday to Friday.", new DateOnly(2026, 6, 20), NewsCategory.HR);

    // ------------------------------------------------------------------ CON-011: HR actions

    [Fact]
    public async Task An_employee_cannot_correct_a_clocking_and_nothing_is_written()
    {
        var w = Build(new StubSessionIdentity("m.torres", isHr: false));
        var controller = new ClockingReportController(w.OwnMonth.Identity(), w.MonthReport, w.Owning());

        await Assert.ThrowsAsync<HrRequiredException>(() => controller.CorrectAsync(
            "m.torres", June22, new CorrectedTimes(new TimeOnly(8, 2), new TimeOnly(17, 3)), "forgot to clock out"));

        Assert.Empty(w.DayStore.Records);
        Assert.Empty(w.Audit.Entries);
    }

    [Fact]
    public async Task An_employee_cannot_read_the_month_report_or_export_it()
    {
        var w = Build(new StubSessionIdentity("m.torres", isHr: false));
        var controller = new ClockingReportController(w.OwnMonth.Identity(), w.MonthReport, w.Owning());

        await Assert.ThrowsAsync<HrRequiredException>(() => controller.MonthAsync(new YearMonth(2026, 6)));
        await Assert.ThrowsAsync<HrRequiredException>(() => controller.ExportCsvAsync(new YearMonth(2026, 6)));
    }

    [Fact]
    public async Task An_employee_cannot_use_the_clocking_history_export()
    {
        var w = Build(new StubSessionIdentity("m.torres", isHr: false));
        var controller = new ClockingHistoryController(w.OwnMonth.Identity(), w.Owning(), w.MonthReport, Clock);

        await Assert.ThrowsAsync<HrRequiredException>(() => controller.ExportCsvAsync());
    }

    [Fact]
    public async Task An_employee_cannot_publish_edit_unpublish_or_feature_news()
    {
        var w = Build(new StubSessionIdentity("m.torres", isHr: false));
        var controller = new PublishNewsController(w.OwnMonth.Identity(), w.Editorial);

        await Assert.ThrowsAsync<HrRequiredException>(() => controller.PublishAsync(Draft(), featured: false));
        await Assert.ThrowsAsync<HrRequiredException>(() => controller.EditAsync(Guid.NewGuid(), Draft(), false));
        await Assert.ThrowsAsync<HrRequiredException>(() => controller.UnpublishAsync(Guid.NewGuid()));
        await Assert.ThrowsAsync<HrRequiredException>(() => controller.SetFeaturedAsync(Guid.NewGuid(), true));

        Assert.Empty(w.NewsStore.Items);
        Assert.Empty(w.Audit.Entries);
    }

    [Fact]
    public async Task An_employee_cannot_assign_or_clear_a_worker_category()
    {
        var w = Build(new StubSessionIdentity("m.torres", isHr: false));
        var controller = new DirectoryController(w.OwnMonth.Identity(), w.People, w.Categories);

        await Assert.ThrowsAsync<HrRequiredException>(() => controller.AssignCategoryAsync("a.ramirez", WorkerCategory.Contractor));
        await Assert.ThrowsAsync<HrRequiredException>(() => controller.ClearCategoryAsync("a.ramirez"));

        Assert.Empty(w.Categories.Audits);
    }

    // ------------------------------------------------------------------ CON-003: the session

    [Fact]
    public async Task An_unauthenticated_request_is_refused_at_every_entry_point()
    {
        var unauthenticated = StubSessionIdentity.Unauthenticated();
        var w = Build(unauthenticated);

        await Assert.ThrowsAsync<InvalidOperationException>(() => new SessionController(unauthenticated).Current());
        await Assert.ThrowsAsync<InvalidOperationException>(() => new ClockingController(unauthenticated, w.Clocking).StatusAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => new ClockingController(unauthenticated, w.Clocking).PressAsync(Guid.NewGuid()));
        await Assert.ThrowsAsync<InvalidOperationException>(() => new ClockingHistoryController(unauthenticated, w.Owning(), w.MonthReport, Clock).OwnMonthAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => new NewsController(unauthenticated, w.Feed).FeaturedAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => new DirectoryController(unauthenticated, w.People, w.Categories).SearchAsync("torres", null, null, null));
        await Assert.ThrowsAsync<InvalidOperationException>(() => new PublishNewsController(unauthenticated, w.Editorial).PublishAsync(Draft(), false));
        await Assert.ThrowsAsync<InvalidOperationException>(() => new ClockingReportController(unauthenticated, w.MonthReport, w.Owning()).MonthAsync(new YearMonth(2026, 6)));

        Assert.Empty(w.DayStore.Records);
        Assert.Empty(w.NewsStore.Items);
    }

    // ------------------------------------------------------------------ CON-008: the identity

    [Fact]
    public async Task A_clocking_press_keys_on_the_session_identity_not_on_a_request_parameter()
    {
        var w = Build(new StubSessionIdentity("m.torres", isHr: false));
        var controller = new ClockingController(w.OwnMonth.Identity(), w.Owning());

        await controller.PressAsync(Guid.NewGuid());

        var record = Assert.Single(w.DayStore.Records);
        Assert.Equal("m.torres", record.AdUserId);
        Assert.Equal(June22, record.WorkDate);
    }

    [Fact]
    public async Task An_HR_publish_is_awarded_to_the_session_actor()
    {
        var w = Build(new StubSessionIdentity("l.gomez", isHr: true));
        var controller = new PublishNewsController(w.OwnMonth.Identity(), w.Editorial);

        var item = await controller.PublishAsync(Draft(), featured: true);

        Assert.Equal("l.gomez", item.AuthorAdUserId);
        Assert.Equal("l.gomez", Assert.Single(w.Audit.Entries).ActorAdUserId);
    }

    [Fact]
    public async Task The_own_month_reads_the_current_Madrid_month_of_the_injected_clock()
    {
        var w = Build(new StubSessionIdentity("m.torres", isHr: false));
        var controller = new ClockingHistoryController(w.OwnMonth.Identity(), w.Owning(), w.MonthReport, Clock);

        await new ClockingController(w.OwnMonth.Identity(), w.Owning()).PressAsync(Guid.NewGuid());
        var days = await controller.OwnMonthAsync();

        Assert.Equal(June22, Assert.Single(days).WorkDate);
    }

    [Fact]
    public async Task An_HR_correction_without_a_reason_is_refused_by_the_subsystem()
    {
        var w = Build(new StubSessionIdentity("l.gomez", isHr: true));
        var controller = new ClockingReportController(w.OwnMonth.Identity(), w.MonthReport, w.Owning());

        await Assert.ThrowsAsync<ReasonRequiredException>(() => controller.CorrectAsync(
            "m.torres", June22, new CorrectedTimes(new TimeOnly(8, 2), null), "   "));

        Assert.Empty(w.DayStore.Records);
    }

    // ------------------------------------------------------------------ F6: the two filters

    [Fact]
    public void An_unrecognised_news_category_is_refused_and_absent_means_no_filter()
    {
        Assert.False(NewsController.TryParseCategory("Finance", out var refused));
        Assert.Null(refused);

        Assert.True(NewsController.TryParseCategory("HR", out var hr));
        Assert.Equal(NewsCategory.HR, hr);

        Assert.True(NewsController.TryParseCategory(null, out var none));
        Assert.Null(none);
    }

    [Fact]
    public void An_unrecognised_worker_category_is_refused_as_the_news_filter_is()
    {
        Assert.False(DirectoryController.TryParseCategory("Seasonal", out _));

        Assert.True(DirectoryController.TryParseCategory("Contractor", out var contractor));
        Assert.Equal(WorkerCategory.Contractor, contractor);

        Assert.True(DirectoryController.TryParseCategory(null, out var none));
        Assert.Null(none);
    }
}
