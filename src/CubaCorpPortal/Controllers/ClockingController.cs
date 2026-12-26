using CubaCorpPortal.Clocking;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Controllers;

/// <summary>
/// CLS-012 ClockingController - UC-001. It holds no rule of its own: the actor comes from
/// the session (INT-008) and the clocking rule from IClockDay (INT-001). The employee's
/// identity is the session's, never a request parameter (CON-008).
/// </summary>
public sealed class ClockingController
{
    private readonly ISessionIdentity _session;
    private readonly IClockDay _clockDay;

    public ClockingController(ISessionIdentity session, IClockDay clockDay)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(clockDay);
        _session = session;
        _clockDay = clockDay;
    }

    /// <summary>The clocking card's state: None, Open or Complete for today (FR-007).</summary>
    public Task<ClockingDayStatus> StatusAsync(CancellationToken ct = default)
        => _clockDay.StatusTodayAsync(_session.Current().AdUserId, ct);

    /// <summary>
    /// One press. The pressId is the client-held key of the retry: a replay resolves to the
    /// stored record and creates none (R003); a press on a complete day is refused (CON-006).
    /// </summary>
    public Task<ClockingDayStatus> PressAsync(Guid pressId, CancellationToken ct = default)
        => _clockDay.PressAsync(_session.Current().AdUserId, pressId, ct);
}
