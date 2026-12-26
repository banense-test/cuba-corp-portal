using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Tests.Fakes;

/// <summary>
/// Runs the delegate as the open transaction: it commits when the work returns and rolls it
/// back when the work throws, the way PortalDataStore does. It records how many transactions
/// were opened and which of the two boundaries was reached (R005).
/// </summary>
public sealed class PassThroughPortalStore : IPortalStore
{
    public int TransactionsOpened { get; private set; }

    public List<string> Log { get; } = new();

    /// <summary>No SQL is reached here: the service tests use in-memory stores.</summary>
    public IPortalSession Session { get; } = new NoSqlSession();

    public async Task<T> InTransactionAsync<T>(Func<IPortalSession, CancellationToken, Task<T>> work, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(work);

        TransactionsOpened++;
        try
        {
            var result = await work(Session, ct);
            Log.Add("commit");
            return result;
        }
        catch
        {
            Log.Add("rollback");
            throw;
        }
    }

    private sealed class NoSqlSession : IPortalSession
    {
        public Task<int> ExecuteAsync(
            string sql,
            IReadOnlyDictionary<string, object?> parameters,
            CancellationToken ct = default)
            => throw new NotSupportedException("the tests do not reach SQL.");

        public Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> QueryAsync(
            string sql,
            IReadOnlyDictionary<string, object?> parameters,
            CancellationToken ct = default)
            => throw new NotSupportedException("the tests do not reach SQL.");

        public Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> ReadAsync(
            string sql,
            IReadOnlyDictionary<string, object?> parameters,
            CancellationToken ct = default)
            => throw new NotSupportedException("the tests do not reach SQL.");
    }
}
