using Npgsql;

namespace CubaCorpPortal.Platform;

/// <summary>
/// CLS-039 PortalDataStore. PostgreSQL 18 through Npgsql with explicit parameterised SQL
/// (NFR-004). One transaction per audited write; the invariants are the indexes of the
/// baseline schema, so no class checks before writing.
/// </summary>
public sealed class PortalDataStore : IPortalStore
{
    private readonly AsyncLocal<NpgsqlTransaction?> _ambient = new();

    public PortalDataStore(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("A PostgreSQL connection string is required (NFR-004).", nameof(connectionString));

        ConnectionString = connectionString;
        Session = new PortalSession(this);
    }

    internal string ConnectionString { get; }

    public IPortalSession Session { get; }

    internal NpgsqlTransaction? AmbientTransaction => _ambient.Value;

    internal NpgsqlTransaction RequireTransaction()
        => _ambient.Value
           ?? throw new InvalidOperationException(
               "No open transaction: a write runs inside IPortalStore.InTransactionAsync so the audited write and " +
               "its audit row commit or neither does (NFR-001, R005).");

    public async Task<T> InTransactionAsync<T>(
        Func<IPortalSession, CancellationToken, Task<T>> work,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(work);

        // Already inside a transaction: join it. This is what makes the audit row land in
        // the caller's transaction rather than in a second one (R005).
        if (_ambient.Value is not null)
            return await work(Session, ct).ConfigureAwait(false);

        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync(ct).ConfigureAwait(false);
        await using var transaction = (NpgsqlTransaction)await connection.BeginTransactionAsync(ct).ConfigureAwait(false);

        _ambient.Value = transaction;
        try
        {
            var result = await work(Session, ct).ConfigureAwait(false);
            await transaction.CommitAsync(ct).ConfigureAwait(false);
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
        finally
        {
            _ambient.Value = null;
        }
    }

    private sealed class PortalSession : IPortalSession
    {
        private readonly PortalDataStore _store;

        public PortalSession(PortalDataStore store) => _store = store;

        public Task<int> ExecuteAsync(
            string sql,
            IReadOnlyDictionary<string, object?> parameters,
            CancellationToken ct = default)
        {
            var transaction = _store.RequireTransaction();
            return ExecuteOn(transaction.Connection!, transaction, sql, parameters, ct);
        }

        public Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> QueryAsync(
            string sql,
            IReadOnlyDictionary<string, object?> parameters,
            CancellationToken ct = default)
        {
            var transaction = _store.RequireTransaction();
            return QueryOn(transaction.Connection!, transaction, sql, parameters, ct);
        }

        public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> ReadAsync(
            string sql,
            IReadOnlyDictionary<string, object?> parameters,
            CancellationToken ct = default)
        {
            var transaction = _store.AmbientTransaction;
            if (transaction is not null)
                return await QueryOn(transaction.Connection!, transaction, sql, parameters, ct).ConfigureAwait(false);

            await using var connection = new NpgsqlConnection(_store.ConnectionString);
            await connection.OpenAsync(ct).ConfigureAwait(false);
            return await QueryOn(connection, null, sql, parameters, ct).ConfigureAwait(false);
        }

        private static async Task<int> ExecuteOn(
            NpgsqlConnection connection,
            NpgsqlTransaction? transaction,
            string sql,
            IReadOnlyDictionary<string, object?> parameters,
            CancellationToken ct)
        {
            await using var command = Build(connection, transaction, sql, parameters);
            return await command.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        private static async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> QueryOn(
            NpgsqlConnection connection,
            NpgsqlTransaction? transaction,
            string sql,
            IReadOnlyDictionary<string, object?> parameters,
            CancellationToken ct)
        {
            await using var command = Build(connection, transaction, sql, parameters);
            await using var reader = await command.ExecuteReaderAsync(ct).ConfigureAwait(false);

            var rows = new List<IReadOnlyDictionary<string, object?>>();
            while (await reader.ReadAsync(ct).ConfigureAwait(false))
            {
                var row = new Dictionary<string, object?>(StringComparer.Ordinal);
                for (var i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                rows.Add(row);
            }

            return rows;
        }

        private static NpgsqlCommand Build(
            NpgsqlConnection connection,
            NpgsqlTransaction? transaction,
            string sql,
            IReadOnlyDictionary<string, object?> parameters)
        {
            var command = new NpgsqlCommand(sql, connection, transaction);
            foreach (var pair in parameters)
                command.Parameters.Add(new NpgsqlParameter(pair.Key, pair.Value ?? DBNull.Value));
            return command;
        }
    }
}
