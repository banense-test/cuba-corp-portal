namespace CubaCorpPortal.Platform;

/// <summary>
/// INT-009 IPortalStore (COMP-008). One transactional handle over the four stored records.
/// The invariants are indexes in the store: the unique key on (adUserId, workDate, pressId),
/// the day-pair partial unique indexes, and the partial unique index over is_featured.
/// A violation is refused, not repaired (CON-006, CON-013, R003).
/// </summary>
public interface IPortalStore
{
    /// <summary>
    /// Runs <paramref name="work"/> inside one database transaction. A call made while a
    /// transaction is already open joins it, so IAuditedWrite.append runs inside the
    /// caller's transaction and both rows commit or neither does (NFR-001, R005).
    /// </summary>
    Task<T> InTransactionAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken ct = default);

    /// <summary>Explicit parameterised SQL inside the open transaction.</summary>
    IPortalSession Session { get; }
}

/// <summary>
/// The explicit-SQL surface of IPortalStore. Npgsql is referenced only by this project,
/// so a subsystem issues SQL here and never opens a connection of its own.
/// </summary>
public interface IPortalSession
{
    /// <summary>A write. Requires an open transaction: a write outside one is refused (R005).</summary>
    Task<int> ExecuteAsync(
        string sql,
        IReadOnlyDictionary<string, object?> parameters,
        CancellationToken ct = default);

    /// <summary>A write that returns rows (INSERT ... RETURNING). Requires an open transaction.</summary>
    Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> QueryAsync(
        string sql,
        IReadOnlyDictionary<string, object?> parameters,
        CancellationToken ct = default);

    /// <summary>
    /// A read. Joins the open transaction when there is one; otherwise runs as its own read
    /// on the store, so a page read needs no explicit transaction.
    /// </summary>
    Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> ReadAsync(
        string sql,
        IReadOnlyDictionary<string, object?> parameters,
        CancellationToken ct = default);
}
