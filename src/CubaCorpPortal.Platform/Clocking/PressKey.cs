using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Clocking;

/// <summary>
/// CLS-022 PressKey - the value the store's unique index expresses: (adUserId, workDate,
/// pressId). A replayed press resolves to the same record, never a second (R003).
/// </summary>
public readonly record struct PressKey(string AdUserId, DateOnly WorkDate, Guid PressId)
{
    public static PressKey Of(ClockingRecord record)
    {
        if (record.PressId is null)
            throw new InvalidOperationException("An HR-appended record carries no press key.");

        return new PressKey(record.AdUserId, record.WorkDate, record.PressId.Value);
    }
}
