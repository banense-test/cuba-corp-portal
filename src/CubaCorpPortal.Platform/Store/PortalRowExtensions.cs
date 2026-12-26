using System.Globalization;

namespace CubaCorpPortal.Platform;

/// <summary>
/// Reading a row returned by IPortalSession.QueryAsync. Npgsql returns timestamptz as a
/// UTC DateTime, so both DateTime and DateTimeOffset are accepted here.
/// </summary>
public static class PortalRowExtensions
{
    public static string? GetStringOrNull(this IReadOnlyDictionary<string, object?> row, string column)
    {
        if (!row.TryGetValue(column, out var value) || value is null)
            return null;
        return Convert.ToString(value, CultureInfo.InvariantCulture);
    }

    public static string GetRequiredString(this IReadOnlyDictionary<string, object?> row, string column)
        => row.GetStringOrNull(column)
           ?? throw new InvalidOperationException($"Column '{column}' is null and is required.");

    public static Guid GetGuid(this IReadOnlyDictionary<string, object?> row, string column)
        => row[column] switch
        {
            Guid value => value,
            string text => Guid.Parse(text),
            var other => throw new InvalidOperationException(
                $"Column '{column}' is not a uuid: {other?.GetType().Name}.")
        };

    public static Guid? GetGuidOrNull(this IReadOnlyDictionary<string, object?> row, string column)
        => row.TryGetValue(column, out var value) && value is not null ? row.GetGuid(column) : null;

    public static DateOnly GetDate(this IReadOnlyDictionary<string, object?> row, string column)
        => row[column] switch
        {
            DateOnly value => value,
            DateTime value => DateOnly.FromDateTime(value),
            string text => DateOnly.Parse(text, CultureInfo.InvariantCulture),
            var other => throw new InvalidOperationException(
                $"Column '{column}' is not a date: {other?.GetType().Name}.")
        };

    public static DateTimeOffset GetInstant(this IReadOnlyDictionary<string, object?> row, string column)
        => row[column] switch
        {
            DateTimeOffset value => value.ToUniversalTime(),
            DateTime value => new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc)),
            var other => throw new InvalidOperationException(
                $"Column '{column}' is not an instant: {other?.GetType().Name}.")
        };

    public static DateTimeOffset? GetInstantOrNull(this IReadOnlyDictionary<string, object?> row, string column)
        => row.TryGetValue(column, out var value) && value is not null ? row.GetInstant(column) : null;
}
