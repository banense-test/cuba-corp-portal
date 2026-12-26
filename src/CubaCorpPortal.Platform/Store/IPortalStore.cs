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
    /// One unit of work: the transaction opens when this is entered, commits when the work
    /// returns and rolls back when it throws. The work is handed the open IPortalSession and
    /// reaches the store through it; no caller holds a connection, a commit or a rollback of
    /// its own. A call made while a transaction is already open joins it, so
    /// IAuditedWrite.append runs inside the caller's transaction and both rows commit or
    /// neither does (NFR-001, R005).
    /// </summary>
    Task<T> InTransactionAsync<T>(
        Func<IPortalSession, CancellationToken, Task<T>> work,
        CancellationToken ct = default);

    /// <summary>
    /// The read surface a repository uses: a read joins the open transaction when there is
    /// one and otherwise runs on its own, so a page read needs no explicit transaction. A
    /// write through it outside a transaction is refused (R005).
    /// </summary>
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
