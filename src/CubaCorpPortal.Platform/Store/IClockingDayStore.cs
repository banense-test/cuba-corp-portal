namespace CubaCorpPortal.Platform;

/// <summary>
/// The repository behind CLS-019 and CLS-023. It offers no update and no delete:
/// CON-010 is expressed by the absence of those operations as much as by the schema.
/// </summary>
public interface IClockingDayStore
{
    Task<IReadOnlyList<ClockingRecord>> LoadDayAsync(string adUserId, DateOnly workDate, CancellationToken ct = default);

    /// <summary>
    /// Appends one record. A record whose press key is already held by a row returns the
    /// stored row and creates none - the store's unique index is the mechanism (R003).
    /// </summary>
    Task<ClockingRecord> AppendAsync(ClockingRecord record, CancellationToken ct = default);

    /// <summary>The records of every employee whose work date falls in the range, one query.</summary>
    Task<IReadOnlyList<ClockingRecord>> LoadMonthAsync(DateOnly fromWorkDate, DateOnly toWorkDate, CancellationToken ct = default);
}
