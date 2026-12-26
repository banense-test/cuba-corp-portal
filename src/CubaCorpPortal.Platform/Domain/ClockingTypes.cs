namespace CubaCorpPortal.Platform;

/// <summary>
/// The derived state of one employee's clocking day (CLS-020, CON-006):
/// at most one pair per employee per calendar date, never crossing midnight.
/// </summary>
public enum DayState
{
    None,
    Open,
    Complete
}

/// <summary>
/// Who appended a clocking record. CON-010: a record is never updated in place and
/// never deleted - an HR correction or insertion APPENDS a record.
/// </summary>
public enum ClockingSource
{
    Employee,
    HrCorrection,
    HrInsertion
}
