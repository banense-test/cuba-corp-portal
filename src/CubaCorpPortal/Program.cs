using System.Globalization;
using CubaCorpPortal.Authentication;
using CubaCorpPortal.Clocking;
using CubaCorpPortal.Controllers;
using CubaCorpPortal.Directory;
using CubaCorpPortal.News;
using CubaCorpPortal.Platform;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// COMP-008 Portal Data Store, COMP-009 Corporate Clock, COMP-007 Access Guard.
builder.Services.AddPortalPlatform(builder.Configuration);

// The four domain subsystems, each reached through the interface it offers.
builder.Services.AddPortalAudit();
builder.Services.AddPortalDirectory(builder.Configuration);
builder.Services.AddPortalClocking();
builder.Services.AddPortalNews();

// CON-003: the portal is an OIDC client of the existing Keycloak. Every use case has the
// authenticated session as its precondition, so every route but /healthz requires one.
builder.Services.AddPortalAuthentication(builder.Configuration);
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

// The controllers of COMP-001: CLS-012 .. CLS-018. Dependencies are injected, never
// constructed, and no controller holds a rule of its own.
builder.Services.AddScoped<ClockingController>();
builder.Services.AddScoped<ClockingHistoryController>();
builder.Services.AddScoped<ClockingReportController>();
builder.Services.AddScoped<NewsController>();
builder.Services.AddScoped<DirectoryController>();
builder.Services.AddScoped<PublishNewsController>();
builder.Services.AddScoped<SessionController>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// A refusal a subsystem states with a message answers a status the screen renders - never a
// silent failure (Design Model, UI Patterns: refusal in place).
app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (HrRequiredException ex) when (!context.Response.HasStarted)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
    catch (ClockingDayCompleteException ex) when (!context.Response.HasStarted)
    {
        context.Response.StatusCode = StatusCodes.Status409Conflict;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
    catch (ReasonRequiredException ex) when (!context.Response.HasStarted)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
    catch (DayShapeInvalidException ex) when (!context.Response.HasStarted)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
    catch (ArgumentException ex) when (!context.Response.HasStarted)
    {
        // The services raise ArgumentException for a refused input (UC-006 A1 and the like).
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
    catch (InvalidOperationException ex) when (!context.Response.HasStarted)
    {
        // A precondition of an operation is not met: an edit of an unpublished item, a
        // featured flag on one, an unknown id (INT-004).
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
    catch (DirectoryUnavailableException ex) when (!context.Response.HasStarted)
    {
        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

app.MapGet("/healthz", () => Results.Ok(new { status = "ok" })).AllowAnonymous();

// ------------------------------------------------------------ CLS-018 session (CON-003)
app.MapGet("/api/session", (SessionController session) => Results.Ok(session.Current()));

app.MapGet("/auth/signin", (string? returnUrl) => Results.Challenge(
        new AuthenticationProperties { RedirectUri = string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl },
        new[] { OpenIdConnectDefaults.AuthenticationScheme }))
    .AllowAnonymous();

app.MapGet("/auth/signout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/");
}).AllowAnonymous();

// ------------------------------------------------------------ CLS-012 UC-001 clocking
// The employee's identity is the session's, never a request parameter (CON-008, CON-011).
app.MapGet("/api/clocking/status", async (ClockingController clocking, CancellationToken ct) =>
    Results.Ok(await clocking.StatusAsync(ct)));

// One press carries the pressId the browser generated and held for the retry (R003). A
// replayed press resolves to the stored record; a press on a complete day is refused.
app.MapPost("/api/clocking/press", async (
    PressRequest request, ClockingController clocking, CancellationToken ct) =>
    Results.Ok(await clocking.PressAsync(request.PressId, ct)));

// ------------------------------------------------------------ CLS-013 UC-002 own month
app.MapGet("/api/clocking/history", async (ClockingHistoryController history, CancellationToken ct) =>
    Results.Ok(await history.OwnMonthAsync(ct)));

// The HR-only [Export CSV (HR)] control of SCR-02: the FR-005 export of the month the card names.
app.MapGet("/api/clocking/history.csv", async (ClockingHistoryController history, CancellationToken ct) =>
    Results.Text(await history.ExportCsvAsync(ct), "text/csv"));

// ------------------------------------------------------------ CLS-017 UC-004 correction
app.MapPost("/api/clocking/correct", async (
    CorrectionRequest request, ClockingReportController report, CancellationToken ct) =>
{
    if (!DateOnly.TryParseExact(request.WorkDate, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var workDate))
        return Results.BadRequest(new { error = "The work date is an ISO 8601 calendar date (yyyy-MM-dd)." });

    var times = new CorrectedTimes(request.ClockIn, request.ClockOut);
    return Results.Ok(await report.CorrectAsync(request.AdUserId, workDate, times, request.Reason ?? string.Empty, ct));
});

// ------------------------------------------------------------ CLS-017 UC-003 report
app.MapGet("/api/report/month", async (
    int year, int month, ClockingReportController report, CancellationToken ct) =>
{
    if (!IsCalendarMonth(year, month))
        return Results.BadRequest(new { error = "The month is a calendar month: year and month 1-12." });

    return Results.Ok(await report.MonthAsync(new YearMonth(year, month), ct));
});

// The FR-005 CSV: the eight columns, the Europe/Madrid month boundary, empty-not-zero.
// CON-002, UC-003 A3: an unreachable directory refuses the export - no local copy exists.
app.MapGet("/api/report/month.csv", async (
    int year, int month, ClockingReportController report, CancellationToken ct) =>
{
    if (!IsCalendarMonth(year, month))
        return Results.BadRequest(new { error = "The month is a calendar month: year and month 1-12." });

    return Results.Text(await report.ExportCsvAsync(new YearMonth(year, month), ct), "text/csv");
});

// ------------------------------------------------------------ CLS-015 UC-010 directory
app.MapGet("/api/directory", async (
    string? term, string? department, string? office, string? category,
    DirectoryController directory, CancellationToken ct) =>
{
    if (!DirectoryController.TryParseCategory(category, out var filter))
        return Results.BadRequest(new { error = "Not one of the four worker categories (CON-001)." });

    return Results.Ok(await directory.SearchAsync(term, department, office, filter, ct));
});

app.MapGet("/api/directory/{adUserId}", async (
    string adUserId, DirectoryController directory, CancellationToken ct) =>
    Results.Ok(await directory.DetailAsync(adUserId, ct)));

// ------------------------------------------------------------ CLS-015 UC-011 category
app.MapPut("/api/directory/{adUserId}/category", async (
    string adUserId, CategoryRequest request, DirectoryController directory, CancellationToken ct) =>
{
    if (request.Category is null)
    {
        await directory.ClearCategoryAsync(adUserId, ct);
        return Results.NoContent();
    }

    if (!WorkerCategoryText.TryParse(request.Category, out var category))
        return Results.BadRequest(new { error = "Not one of the four worker categories (CON-001)." });

    await directory.AssignCategoryAsync(adUserId, category, ct);
    return Results.NoContent();
});

// ------------------------------------------------------------ CLS-014 UC-005 news feed
app.MapGet("/api/news", async (string? category, NewsController news, CancellationToken ct) =>
{
    if (!NewsController.TryParseCategory(category, out var filter))
        return Results.BadRequest(new { error = "Not one of the four news categories: General, HR, IT, Events (FR-008)." });

    return Results.Ok(new
    {
        featured = await news.FeaturedAsync(ct),
        items = await news.ListAsync(filter, ct)
    });
});

app.MapGet("/api/news/{newsItemId:guid}", async (
    Guid newsItemId, NewsController news, CancellationToken ct) =>
    Results.Ok(await news.ReadAsync(newsItemId, ct)));

// CLS-014 UC-009: HR features or unfeatures an item. Featuring one un-features the previous one.
app.MapPut("/api/news/{newsItemId:guid}/featured", async (
    Guid newsItemId, FeaturedRequest request, NewsController news, CancellationToken ct) =>
    Results.Ok(await news.SetFeaturedAsync(newsItemId, request.Featured, ct)));

// ------------------------------------------------------------ CLS-016 UC-006..UC-009
app.MapPost("/api/news", async (
    NewsRequest request, PublishNewsController publish, CancellationToken ct) =>
{
    if (!TryBuildDraft(request, out var draft))
        return Results.BadRequest(new { error = "The news draft is missing its title, body, date or category (FR-011)." });

    return Results.Ok(await publish.PublishAsync(draft, request.Featured, ct));
});

app.MapPut("/api/news/{newsItemId:guid}", async (
    Guid newsItemId, NewsRequest request, PublishNewsController publish, CancellationToken ct) =>
{
    if (!TryBuildDraft(request, out var draft))
        return Results.BadRequest(new { error = "The news draft is missing its title, body, date or category (FR-011)." });

    return Results.Ok(await publish.EditAsync(newsItemId, draft, request.Featured, ct));
});

// Unpublishing hides the item; the record stays (CON-012). There is no delete route.
app.MapPost("/api/news/{newsItemId:guid}/unpublish", async (
    Guid newsItemId, PublishNewsController publish, CancellationToken ct) =>
    Results.Ok(await publish.UnpublishAsync(newsItemId, ct)));

app.MapPut("/api/news/{newsItemId:guid}/featured/editorial", async (
    Guid newsItemId, FeaturedRequest request, PublishNewsController publish, CancellationToken ct) =>
    Results.Ok(await publish.SetFeaturedAsync(newsItemId, request.Featured, ct)));

app.MapRazorPages();

app.Run();

static bool IsCalendarMonth(int year, int month)
    => year is >= 2000 and <= 9999 && month is >= 1 and <= 12;

static bool TryBuildDraft(NewsRequest request, out NewsDraft draft)
{
    draft = default!;

    if (!DateOnly.TryParseExact(request.PublishedOn, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var publishedOn))
        return false;

    if (!NewsCategoryText.TryParse(request.Category, out var category))
        return false;

    draft = new NewsDraft(request.Title ?? string.Empty, request.Body ?? string.Empty, publishedOn, category);
    return true;
}

/// <summary>The one piece of client state the architecture asks for: the press identifier.</summary>
public sealed record PressRequest(Guid PressId);

/// <summary>Null clears the worker category - absent is a valid state (CON-009).</summary>
public sealed record CategoryRequest(string? Category);

/// <summary>UC-004: the two Europe/Madrid wall-clock times and the free-text reason.</summary>
public sealed record CorrectionRequest(string AdUserId, string? WorkDate, TimeOnly ClockIn, TimeOnly? ClockOut, string? Reason);

/// <summary>UC-006, UC-007: the fields the publishing and edit forms submit.</summary>
public sealed record NewsRequest(string? Title, string? Body, string? PublishedOn, string? Category, bool Featured);

/// <summary>UC-009: sets or clears the featured flag.</summary>
public sealed record FeaturedRequest(bool Featured);
