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

// The clocking status of the signed-in employee - the seam CLS-012 reads.
// NFR-002: one read, one transaction, no hop to Active Directory on the press path.
app.MapGet("/api/clocking/status", async (ISessionIdentity session, IClockDay clock, CancellationToken ct) =>
{
    var actor = session.Current();
    return Results.Ok(await clock.StatusTodayAsync(actor.AdUserId, ct));
});

app.MapRazorPages();

app.Run();
