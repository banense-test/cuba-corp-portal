using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Controllers;

/// <summary>
/// CLS-018 SessionController - the session precondition of every use case (CON-003). It
/// resolves the actor and the HR level from the authenticated session (INT-008) and never
/// from a request parameter (CON-008, CON-011).
/// </summary>
public sealed class SessionController
{
    private readonly ISessionIdentity _session;

    public SessionController(ISessionIdentity session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
    }

    /// <summary>The actor of the current request, as resolved once at OIDC sign-in.</summary>
    public SessionIdentity Current() => _session.Current();
}
