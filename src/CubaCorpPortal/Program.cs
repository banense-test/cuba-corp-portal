using CubaCorpPortal.Audit;
using CubaCorpPortal.Clocking;
using CubaCorpPortal.Directory;
using CubaCorpPortal.News;
using CubaCorpPortal.Platform;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// COMP-008 Portal Data Store, COMP-009 Corporate Clock, COMP-007 Access Guard.
builder.Services.AddPortalPlatform(builder.Configuration);

// The four domain subsystems, each reached through the interface it offers.
builder.Services.AddPortalAudit();
builder.Services.AddPortalDirectory(builder.Configuration);
builder.Services.AddPortalClocking();
builder.Services.AddPortalNews();

var app = builder.Build();

app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));

// ---------------------------------------------------------------- UC-001 clocking
// The employee's identity is the session's, never a request parameter (CON-008, CON-011).
app.MapGet("/api/clocking/status", async (ISessionIdentity session, IClockDay clock, CancellationToken ct) =>
{
    var actor = session.Current();
    return Results.Ok(await clock.StatusTodayAsync(actor.AdUserId, ct));
});

// One press carries the pressId the browser generated and held for the retry (R003). A
// replayed press resolves to the stored record; a press on a complete day is refused.
app.MapPost("/api/clocking/press", async (
    PressRequest request, ISessionIdentity session, IClockDay clock, CancellationToken ct) =>
{
    var actor = session.Current();

    try
    {
        var status = await clock.PressAsync(actor.AdUserId, request.PressId, ct);
        return Results.Ok(status);
    }
    catch (ClockingDayCompleteException ex)
    {
        return Results.Conflict(new { error = ex.Message });
    }
});

// ---------------------------------------------------------------- UC-003 export
app.MapGet("/api/report/month", async (
    int year, int month, ISessionIdentity session, IMonthReport report, CancellationToken ct) =>
{
    var actor = session.Current();
    if (!actor.IsHr)
        return Results.Forbid();

    var result = await report.MonthAsync(new YearMonth(year, month), ct);
    return Results.Ok(result);
});

// The FR-005 CSV: the eight columns, the Europe/Madrid month boundary, empty-not-zero.
// CON-002, UC-003 A3: an unreachable directory refuses the export - no local copy exists.
app.MapGet("/api/report/month.csv", async (
    int year, int month, ISessionIdentity session, IMonthReport report, CancellationToken ct) =>
{
    var actor = session.Current();
    if (!actor.IsHr)
        return Results.Forbid();

    try
    {
        var csv = await report.ExportCsvAsync(new YearMonth(year, month), ct);
        return Results.Text(csv, "text/csv");
    }
    catch (DirectoryUnavailableException)
    {
        return Results.Problem("The export could not be produced: Active Directory cannot be read now (CON-002).");
    }
});

// ---------------------------------------------------------------- UC-010 directory
app.MapGet("/api/directory", async (
    string? term, string? department, string? office, string? category,
    ISessionIdentity session, IPersonLookup people, CancellationToken ct) =>
{
    session.Current();

    WorkerCategory? filter = null;
    if (!string.IsNullOrWhiteSpace(category))
    {
        if (!WorkerCategoryText.TryParse(category, out var parsed))
            return Results.BadRequest(new { error = "Not one of the four worker categories (CON-001)." });
        filter = parsed;
    }

    try
    {
        return Results.Ok(await people.SearchAsync(term, department, office, filter, ct));
    }
    catch (DirectoryUnavailableException)
    {
        return Results.Problem("The directory cannot be read now (UC-010 A2).");
    }
});

// ---------------------------------------------------------------- UC-011 category
app.MapPut("/api/directory/{adUserId}/category", async (
    string adUserId, CategoryRequest request, ISessionIdentity session, ICategoryLink categories, CancellationToken ct) =>
{
    var actor = session.Current();
    if (!actor.IsHr)
        return Results.Forbid();

    if (request.Category is null)
    {
        await categories.ClearAsync(adUserId, actor.AdUserId, ct);
        return Results.NoContent();
    }

    if (!WorkerCategoryText.TryParse(request.Category, out var category))
        return Results.BadRequest(new { error = "Not one of the four worker categories (CON-001)." });

    await categories.AssignAsync(adUserId, category, actor.AdUserId, ct);
    return Results.NoContent();
});

// ---------------------------------------------------------------- UC-005 news
app.MapGet("/api/news", async (
    string? category, ISessionIdentity session, INewsFeed feed, CancellationToken ct) =>
{
    session.Current();

    NewsCategory? filter = null;
    if (!string.IsNullOrWhiteSpace(category) && Enum.TryParse<NewsCategory>(category, true, out var parsed))
        filter = parsed;

    return Results.Ok(new
    {
        featured = await feed.FeaturedAsync(ct),
        items = await feed.ListAsync(filter, ct)
    });
});

app.MapRazorPages();

app.Run();

/// <summary>The one piece of client state the architecture asks for: the press identifier.</summary>
public sealed record PressRequest(Guid PressId);

/// <summary>Null clears the worker category - absent is a valid state (CON-009).</summary>
public sealed record CategoryRequest(string? Category);
