using CubaCorpPortal.Platform;
using Npgsql;
using Xunit;

namespace CubaCorpPortal.Tests.Integration;

/// <summary>
/// A disposable PostgreSQL 18 database for the integration tests of docs/CONTRIBUTING.md
/// section 4 "Tests": the connection string is read from CUBA_PORTAL_TEST_POSTGRES. When no
/// database is configured the case reports Skipped with the reason - a measure not taken is
/// never a measure passed (NFR-004).
/// </summary>
internal static class PostgresTestDatabase
{
    public const string VariableName = "CUBA_PORTAL_TEST_POSTGRES";

    /// <summary>Applies V001__baseline.sql (re-runnable) and clears the four tables.</summary>
    public static async Task<string> PrepareAsync()
    {
        var connectionString = Environment.GetEnvironmentVariable(VariableName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Assert.Skip($"{VariableName} is not set: no PostgreSQL 18 database to run this measure against (NFR-004).");
        }

        await using (var connection = new NpgsqlConnection(connectionString))
        {
            await connection.OpenAsync();

            await using (var schema = new NpgsqlCommand(BaselineSchema.Load(), connection))
                await schema.ExecuteNonQueryAsync();

            await using var truncate = new NpgsqlCommand(
                "TRUNCATE clocking_record, audit_record, news_item, worker_category_link", connection);
            await truncate.ExecuteNonQueryAsync();
        }

        return connectionString!;
    }
}
