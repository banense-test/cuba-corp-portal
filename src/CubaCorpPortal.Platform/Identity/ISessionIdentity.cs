using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace CubaCorpPortal.Platform;

/// <summary>CLS-033 SessionIdentity - the actor, resolved once at OIDC sign-in.</summary>
public sealed record SessionIdentity(string AdUserId, string SamAccountName, bool IsHr);

/// <summary>
/// INT-008 ISessionIdentity (COMP-007). The identity and the HR level come from the
/// authenticated session and are never read from a request parameter
/// (CON-003, CON-008, CON-011).
/// </summary>
public interface ISessionIdentity
{
    SessionIdentity Current();
}

/// <summary>
/// The claim names the deployed Keycloak maps the AD identity to. CON-008 fixes the
/// portal's employee identifier as the sAMAccountName - the only identifier guaranteed
/// populated and unique in all three offices - so the AD user id the portal keys on is
/// that login name.
/// </summary>
public sealed record SessionClaimsOptions
{
    public string AdUserIdClaim { get; init; } = "preferred_username";
    public string SamAccountNameClaim { get; init; } = "preferred_username";
    public string HrGroupClaim { get; init; } = "groups";
    public string HrGroupValue { get; init; } = "hr";
}

/// <summary>CLS-030 SessionIdentityProvider.</summary>
public sealed class SessionIdentityProvider : ISessionIdentity
{
    private readonly IHttpContextAccessor _http;
    private readonly SessionClaimsOptions _options;

    public SessionIdentityProvider(IHttpContextAccessor http, SessionClaimsOptions options)
    {
        _http = http;
        _options = options;
    }

    public SessionIdentity Current()
    {
        var principal = _http.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
            throw new InvalidOperationException(
                "No authenticated session: ISessionIdentity.current() requires an OIDC session (CON-003).");

        var adUserId = principal.FindFirst(_options.AdUserIdClaim)?.Value;
        var samAccountName = principal.FindFirst(_options.SamAccountNameClaim)?.Value;

        if (string.IsNullOrWhiteSpace(adUserId) || string.IsNullOrWhiteSpace(samAccountName))
            throw new InvalidOperationException(
                "The session carries no AD user id or sAMAccountName claim (CON-008).");

        var isHr = principal.FindAll(_options.HrGroupClaim).Any(
            claim => string.Equals(claim.Value, _options.HrGroupValue, StringComparison.OrdinalIgnoreCase));

        return new SessionIdentity(adUserId, samAccountName, isHr);
    }
}
