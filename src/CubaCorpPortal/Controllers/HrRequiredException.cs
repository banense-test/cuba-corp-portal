namespace CubaCorpPortal.Controllers;

/// <summary>
/// CON-011: the second authorization level. A member of the HR AD group performs the HR
/// actions; everybody else is an employee. The controller checks the level again - a hidden
/// sidebar entry is not a control.
/// </summary>
public sealed class HrRequiredException : Exception
{
    public HrRequiredException(string action)
        : base($"{action} is an HR action: it requires a member of the HR AD group (CON-011).")
    {
        Action = action;
    }

    public string Action { get; }
}
