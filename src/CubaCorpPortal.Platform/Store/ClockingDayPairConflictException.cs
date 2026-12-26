namespace CubaCorpPortal.Platform;

/// <summary>
/// The store refused a second employee clocking row for the same employee and calendar
/// day: the day-pair partial unique indexes hold CON-006 whichever request arrives first.
/// </summary>
public sealed class ClockingDayPairConflictException : Exception
{
    public ClockingDayPairConflictException(string constraintName, Exception inner)
        : base($"The store refused the clocking record on constraint '{constraintName}' (CON-006).", inner)
        => ConstraintName = constraintName;

    public string ConstraintName { get; }
}
