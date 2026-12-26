using CubaCorpPortal.Directory;

namespace CubaCorpPortal.Tests.Fakes;

public sealed class FakeCategoryLink : ICategoryLink
{
    private readonly Dictionary<string, WorkerCategory> _categories = new(StringComparer.Ordinal);

    public List<string> Audits { get; } = new();

    public void Seed(string adUserId, WorkerCategory category) => _categories[adUserId] = category;

    public Task<IReadOnlyDictionary<string, WorkerCategory>> ForUserIdsAsync(
        IReadOnlyCollection<string> adUserIds,
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyDictionary<string, WorkerCategory>>(
            _categories.Where(pair => adUserIds.Contains(pair.Key))
                       .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal));

    public Task AssignAsync(string adUserId, WorkerCategory category, string actorAdUserId, CancellationToken ct = default)
    {
        _categories[adUserId] = category;
        Audits.Add($"set:{adUserId}:{category}:{actorAdUserId}");
        return Task.CompletedTask;
    }

    public Task ClearAsync(string adUserId, string actorAdUserId, CancellationToken ct = default)
    {
        _categories.Remove(adUserId);
        Audits.Add($"clear:{adUserId}:{actorAdUserId}");
        return Task.CompletedTask;
    }
}
