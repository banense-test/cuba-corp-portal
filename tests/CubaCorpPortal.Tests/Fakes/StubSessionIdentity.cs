using System.Security.Claims;
using CubaCorpPortal.Platform;
using Microsoft.AspNetCore.Http;

namespace CubaCorpPortal.Tests.Fakes;

/// <summary>
/// ISessionIdentity over a fixed actor, or over the real SessionIdentityProvider when the
/// case needs the unauthenticated path (CON-003, CON-011).
/// </summary>
public sealed class StubSessionIdentity : ISessionIdentity
{
    private readonly SessionIdentity _actor;

    public StubSessionIdentity(string adUserId, bool isHr)
        => _actor = new SessionIdentity(adUserId, adUserId, isHr);

    public SessionIdentity Current() => _actor;

    /// <summary>The production provider over a principal with no authenticated identity.</summary>
    public static ISessionIdentity Unauthenticated()
    {
        var accessor = new UnauthenticatedAccessor
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity()) }
        };
        return new SessionIdentityProvider(accessor, new SessionClaimsOptions());
    }

    private sealed class UnauthenticatedAccessor : IHttpContextAccessor
    {
        public HttpContext? HttpContext { get; set; }
    }
}
