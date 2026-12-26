using CubaCorpPortal.Audit;
using CubaCorpPortal.Clocking;
using CubaCorpPortal.Directory;
using CubaCorpPortal.News;
using CubaCorpPortal.Platform;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// COMP-008 Portal Data Store, COMP-009 Corporate Clock, COMP-007 Access Guard.
builder.Services.AddPortalPlatform(builder.Configuration);

// The five subsystems, reached only through the interfaces each offers.
builder.Services.AddPortalAudit();
builder.Services.AddPortalDirectory(builder.Configuration);
builder.Services.AddPortalClocking();
builder.Services.AddPortalNews();

var app = builder.Build();

// NFR-002: the clocking response is a server round trip in one transaction.
app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));

// The clocking status of the signed-in employee - the seam the Home page reads.
app.MapGet("/api/clocking/status", async (ISessionIdentity session, IClockDay clock, CancellationToken ct) =>
{
    var actor = session.Current();
    var status = await clock.StatusTodayAsync(actor.AdUserId, ct);
    return Results.Ok(status);
});

app.MapRazorPages();

app.Run();
