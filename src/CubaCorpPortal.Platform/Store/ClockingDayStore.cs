using Npgsql;

namespace CubaCorpPortal.Platform;

/// <summary>
/// The Npgsql repository over TBL-001 clocking_record. Explicit parameterised SQL,
/// no object-relational mapper (SAD ADR: persistence is PostgreSQL 18 read through
/// Npgsql with explicit SQL).
/// </summary>
public sealed class ClockingDayStore : IClockingDayStore
{
    private const string SelectColumns =
        "clocking_id, append_seq, ad_user_id, work_date, press_id, clock_in_utc, " +
        "clock_out_utc, source, recorded_by, recorded_at_utc, previous_value, reason";

    private readonly IPortalSession _session;

    public ClockingDayStore(IPortalStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _session = store.Session;
    }

    public async Task<IReadOnlyList<ClockingRecord>> LoadDayAsync(
        string adUserId,
        DateOnly workDate,
        CancellationToken ct = default)
    {
        var rows = await _session.ReadAsync(
            $"SELECT {SelectColumns} FROM clocking_record " +
            "WHERE ad_user_id = @ad_user_id AND work_date = @work_date " +
            "ORDER BY append_seq",
            new Dictionary<string, object?>
            {
                ["@ad_user_id"] = adUserId,
                ["@work_date"] = workDate
            },
            ct).ConfigureAwait(false);

        return rows.Select(Map).ToList();
    }

    public async Task<ClockingRecord> AppendAsync(ClockingRecord record, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(record);

        var parameters = new Dictionary<string, object?>
        {
            ["@clocking_id"] = record.ClockingId,
            ["@ad_user_id"] = record.AdUserId,
            ["@work_date"] = record.WorkDate,
            ["@press_id"] = record.PressId,
            ["@clock_in_utc"] = record.ClockInUtc,
            ["@clock_out_utc"] = record.ClockOutUtc,
            ["@source"] = record.Source.ToString(),
            ["@recorded_by"] = record.RecordedBy,
            ["@recorded_at_utc"] = record.RecordedAtUtc,
            ["@previous_value"] = record.PreviousValue,
            ["@reason"] = record.Reason
        };

        const string insert =
            "INSERT INTO clocking_record " +
            "(clocking_id, ad_user_id, work_date, press_id, clock_in_utc, clock_out_utc, " +
            " source, recorded_by, recorded_at_utc, previous_value, reason) " +
            "VALUES " +
            "(@clocking_id, @ad_user_id, @work_date, @press_id, @clock_in_utc, @clock_out_utc, " +
            " @source, @recorded_by, @recorded_at_utc, @previous_value, @reason) ";

        try
        {
            if (record.PressId is not null)
            {
                // R003: the unique index on (ad_user_id, work_date, press_id) is the mechanism.
                // A replay of the same press key conflicts and stores nothing.
                var inserted = await _session.QueryAsync(
                    insert + "ON CONFLICT (ad_user_id, work_date, press_id) WHERE press_id IS NOT NULL " +
                    $"DO NOTHING RETURNING {SelectColumns}",
                    parameters,
                    ct).ConfigureAwait(false);

                if (inserted.Count == 1)
                    return Map(inserted[0]);

                var stored = await _session.QueryAsync(
                    $"SELECT {SelectColumns} FROM clocking_record " +
                    "WHERE ad_user_id = @ad_user_id AND work_date = @work_date AND press_id = @press_id",
                    parameters,
                    ct).ConfigureAwait(false);

                if (stored.Count == 1)
                    return Map(stored[0]);

                throw new InvalidOperationException("The clocking record was neither appended nor found.");
            }

            var row = await _session.QueryAsync(insert + $"RETURNING {SelectColumns}", parameters, ct)
                .ConfigureAwait(false);

            if (row.Count != 1)
                throw new InvalidOperationException("The clocking record could not be appended.");

            return Map(row[0]);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            // The day-pair partial unique indexes (ux_clocking_day_open, ux_clocking_day_complete)
            // refuse a second employee row for the day: CON-006, held by the store.
            throw new ClockingDayPairConflictException(ex.ConstraintName ?? "clocking_record", ex);
        }
    }

    public async Task<IReadOnlyList<ClockingRecord>> LoadMonthAsync(
        DateOnly fromWorkDate,
        DateOnly toWorkDate,
        CancellationToken ct = default)
    {
        var rows = await _session.ReadAsync(
            $"SELECT {SelectColumns} FROM clocking_record " +
            "WHERE work_date >= @from_work_date AND work_date <= @to_work_date " +
            "ORDER BY work_date, ad_user_id, append_seq",
            new Dictionary<string, object?>
            {
                ["@from_work_date"] = fromWorkDate,
                ["@to_work_date"] = toWorkDate
            },
            ct).ConfigureAwait(false);

        return rows.Select(Map).ToList();
    }

    private static ClockingRecord Map(IReadOnlyDictionary<string, object?> row) => new()
    {
        ClockingId = row.GetGuid("clocking_id"),
        AppendSeq = Convert.ToInt64(row["append_seq"]),
        AdUserId = row.GetRequiredString("ad_user_id"),
        WorkDate = row.GetDate("work_date"),
        PressId = row.GetGuidOrNull("press_id"),
        ClockInUtc = row.GetInstant("clock_in_utc"),
        ClockOutUtc = row.GetInstantOrNull("clock_out_utc"),
        Source = Enum.Parse<ClockingSource>(row.GetRequiredString("source")),
        RecordedBy = row.GetRequiredString("recorded_by"),
        RecordedAtUtc = row.GetInstant("recorded_at_utc"),
        PreviousValue = row.GetStringOrNull("previous_value"),
        Reason = row.GetStringOrNull("reason")
    };
}
