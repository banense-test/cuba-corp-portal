using System.Reflection;

namespace CubaCorpPortal.Platform;

/// <summary>
/// V001__baseline.sql, the schema of TBL-001 to TBL-004 (Design Model, Persistent Data
/// Classes). Applied once by Infrastructure on the PostgreSQL 18 estate (NFR-004).
/// </summary>
public static class BaselineSchema
{
    public const string ResourceName = "CubaCorpPortal.Platform.Migrations.V001__baseline.sql";

    public static string Load()
    {
        var assembly = typeof(BaselineSchema).Assembly;
        using var stream = assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded schema '{ResourceName}' is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
