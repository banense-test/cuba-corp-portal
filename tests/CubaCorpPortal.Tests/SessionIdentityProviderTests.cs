using System.Security.Claims;
using CubaCorpPortal.Platform;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>
/// INT-008 ISessionIdentity: the actor and the two authorization levels come from the
/// authenticated session (CON-003, CON-008, CON-011), never from a request parameter.
/// </summary>
public class SessionIdentityProviderTests
{
    private sealed class StubHttpContextAccessor : IHttpContextAccessor
    {
        public HttpContext? HttpContext { get; set; }
    }

    private static (SessionIdentityProvider Provider, StubHttpContextAccessor Accessor) Build(params Claim[] claims)
    {
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var accessor = new StubHttpContextAccessor
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return (new SessionIdentityProvider(accessor, new SessionClaimsOptions()), accessor);
    }

    [Fact]
    public void An_HR_group_member_is_resolved_as_HR()
    {
        var (provider, _) = Build(
            new Claim("preferred_username", "l.gomez"),
            new Claim("groups", "employees"),
            new Claim("groups", "HR"));

        var actor = provider.Current();

        Assert.Equal("l.gomez", actor.AdUserId);
        Assert.Equal("l.gomez", actor.SamAccountName);
        Assert.True(actor.IsHr);
    }

    [Fact]
    public void A_worker_outside_the_HR_group_is_an_employee()
    {
        var (provider, _) = Build(
            new Claim("preferred_username", "m.torres"),
            new Claim("groups", "employees"));

        var actor = provider.Current();

        Assert.False(actor.IsHr);
        Assert.Equal("m.torres", actor.SamAccountName);
    }

    [Fact]
    public void An_unauthenticated_session_is_refused()
    {
        var (provider, accessor) = Build(new Claim("preferred_username", "m.torres"));
        accessor.HttpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity())
        };

        Assert.Throws<InvalidOperationException>(() => provider.Current());
    }

    [Fact]
    public void A_session_without_the_identifier_claim_is_refused()
    {
        var (provider, _) = Build(new Claim("groups", "HR"));

        Assert.Throws<InvalidOperationException>(() => provider.Current());
    }
}
