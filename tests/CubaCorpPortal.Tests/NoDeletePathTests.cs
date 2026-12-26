using Xunit;
using IODirectory = System.IO.Directory;

namespace CubaCorpPortal.Tests;

/// <summary>
/// CON-010 and CON-012 as an absence: no source file issues an UPDATE or a DELETE against
/// a clocking record, and none issues a DELETE against a news item. A path that added one
/// would breach the declared constraint, so the absence is asserted.
/// </summary>
public class NoDeletePathTests
{
    private static string Repo()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null
               && !File.Exists(Path.Combine(directory.FullName, "CubaCorpPortal.slnx"))
               && !File.Exists(Path.Combine(directory.FullName, "CubaCorpPortal.sln")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        return directory!.FullName;
    }

    private static IEnumerable<FileInfo> Sources(string folder)
        => IODirectory.Exists(folder)
            ? IODirectory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories)
                         .Select(path => new FileInfo(path))
                         .Where(file => !file.FullName.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                                        && !file.FullName.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
            : Enumerable.Empty<FileInfo>();

    [Fact]
    public void No_source_file_deletes_or_updates_a_clocking_record()
    {
        var folder = Path.Combine(Repo(), "src");
        var offenders = Sources(folder)
            .Where(file =>
            {
                var text = File.ReadAllText(file.FullName);
                return text.Contains("DELETE FROM clocking_record", StringComparison.OrdinalIgnoreCase)
                       || text.Contains("UPDATE clocking_record", StringComparison.OrdinalIgnoreCase);
            })
            .Select(file => file.Name)
            .ToList();

        Assert.Empty(offenders);
    }

    [Fact]
    public void No_source_file_deletes_a_news_item()
    {
        var folder = Path.Combine(Repo(), "src");
        var offenders = Sources(folder)
            .Where(file => File.ReadAllText(file.FullName)
                .Contains("DELETE FROM news_item", StringComparison.OrdinalIgnoreCase))
            .Select(file => file.Name)
            .ToList();

        Assert.Empty(offenders);
    }

    [Fact]
    public void No_source_file_deletes_an_audit_record()
    {
        var folder = Path.Combine(Repo(), "src");
        var offenders = Sources(folder)
            .Where(file => File.ReadAllText(file.FullName)
                .Contains("DELETE FROM audit_record", StringComparison.OrdinalIgnoreCase))
            .Select(file => file.Name)
            .ToList();

        Assert.Empty(offenders);
    }
}
