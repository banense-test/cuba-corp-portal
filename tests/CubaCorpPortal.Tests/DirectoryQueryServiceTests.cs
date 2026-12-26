using CubaCorpPortal.Directory;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>
/// UC-010 against CLS-026 DirectoryQueryService: the live read joined with the local
/// category, an attribute AD holds empty kept empty (R001), and the category filter that
/// narrows the result and decides no access (CON-014).
/// </summary>
public class DirectoryQueryServiceTests
{
    private sealed class StubDirectory : IPersonDirectory
    {
        public List<DirectoryEntry> Entries { get; } = new();
        public int SearchCalls { get; private set; }
        public string? LastTerm { get; private set; }

        public Task<IReadOnlyList<DirectoryEntry>> SearchAsync(string? term, string? department, string? office, CancellationToken ct = default)
        {
            SearchCalls++;
            LastTerm = term;
            return Task.FromResult<IReadOnlyList<DirectoryEntry>>(Entries);
        }

        public Task<DirectoryEntry?> ReadAsync(string adUserId, CancellationToken ct = default)
            => Task.FromResult(Entries.FirstOrDefault(e => e.AdUserId == adUserId));

        public Task<IReadOnlyDictionary<string, string>> ResolveNamesAsync(IReadOnlyCollection<string> adUserIds, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyDictionary<string, string>>(
                new Dictionary<string, string>(StringComparer.Ordinal));
    }

    private static (DirectoryQueryService Service, StubDirectory Directory, FakeCategoryLink Categories) Build()
    {
        var directory = new StubDirectory();
        var categories = new FakeCategoryLink();
        return (new DirectoryQueryService(directory, categories), directory, categories);
    }

    [Fact]
    public async Task A_search_reads_the_directory_once_and_joins_the_category()
    {
        var (service, directory, categories) = Build();
        directory.Entries.Add(new DirectoryEntry { AdUserId = "l.gomez", Name = "Laura Gomez" });
        categories.Seed("l.gomez", WorkerCategory.FullTime);

        var result = await service.SearchAsync("gomez", null, null, null);

        Assert.Equal(1, directory.SearchCalls);
        Assert.Equal("gomez", directory.LastTerm);
        var entry = Assert.Single(result);
        Assert.Equal(WorkerCategory.FullTime, entry.Category);
    }

    [Fact]
    public async Task A_field_Active_Directory_holds_empty_is_returned_empty_and_never_filled()
    {
        var (service, directory, _) = Build();
        directory.Entries.Add(new DirectoryEntry
        {
            AdUserId = "a.ramirez",
            Name = "Ana Ramirez",
            JobTitle = string.Empty,
            Extension = string.Empty,
            Department = "IT",
            Office = "Santiago",
            Email = "a.ramirez@cubacorp.cu"
        });

        var result = await service.SearchAsync("ramirez", null, null, null);

        var entry = Assert.Single(result);
        Assert.Equal(string.Empty, entry.JobTitle);
        Assert.Equal(string.Empty, entry.Extension);
        Assert.Equal("IT", entry.Department);
    }

    [Fact]
    public async Task A_worker_with_no_category_link_is_returned_with_no_category()
    {
        var (service, directory, _) = Build();
        directory.Entries.Add(new DirectoryEntry { AdUserId = "m.torres", Name = "Miguel Torres" });

        var result = await service.SearchAsync(null, null, null, null);

        Assert.Null(Assert.Single(result).Category);
    }

    [Fact]
    public async Task The_category_filter_narrows_the_result()
    {
        var (service, directory, categories) = Build();
        directory.Entries.Add(new DirectoryEntry { AdUserId = "l.gomez", Name = "Laura Gomez" });
        directory.Entries.Add(new DirectoryEntry { AdUserId = "a.ramirez", Name = "Ana Ramirez" });
        categories.Seed("l.gomez", WorkerCategory.FullTime);
        categories.Seed("a.ramirez", WorkerCategory.Contractor);

        var contractors = await service.SearchAsync(null, null, null, WorkerCategory.Contractor);

        var entry = Assert.Single(contractors);
        Assert.Equal("a.ramirez", entry.AdUserId);
    }

    [Fact]
    public async Task A_filter_matching_no_category_link_returns_nothing()
    {
        var (service, directory, _) = Build();
        directory.Entries.Add(new DirectoryEntry { AdUserId = "m.torres", Name = "Miguel Torres" });

        var result = await service.SearchAsync(null, null, null, WorkerCategory.Intern);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Detail_reads_one_person_with_the_joined_category()
    {
        var (service, directory, categories) = Build();
        directory.Entries.Add(new DirectoryEntry { AdUserId = "l.gomez", Name = "Laura Gomez" });
        categories.Seed("l.gomez", WorkerCategory.FullTime);

        var entry = await service.DetailAsync("l.gomez");

        Assert.NotNull(entry);
        Assert.Equal(WorkerCategory.FullTime, entry!.Category);
    }

    [Fact]
    public async Task Detail_for_an_unknown_id_returns_nothing()
    {
        var (service, _, _) = Build();

        Assert.Null(await service.DetailAsync("nobody"));
        Assert.Null(await service.DetailAsync("  "));
    }
}
