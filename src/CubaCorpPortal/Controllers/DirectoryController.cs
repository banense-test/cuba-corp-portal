using CubaCorpPortal.Directory;
using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Controllers;

/// <summary>
/// CLS-015 DirectoryController - UC-010 (the directory search over Active Directory) and
/// UC-011 (HR assigns or clears the worker category from the directory screen itself).
/// The six AD-sourced fields are read-only: no operation of this controller edits one
/// (CON-002). The category is descriptive only and decides no access (CON-014).
/// </summary>
public sealed class DirectoryController
{
    private readonly ISessionIdentity _session;
    private readonly IPersonLookup _people;
    private readonly ICategoryLink _categories;

    public DirectoryController(ISessionIdentity session, IPersonLookup people, ICategoryLink categories)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(people);
        ArgumentNullException.ThrowIfNull(categories);
        _session = session;
        _people = people;
        _categories = categories;
    }

    public Task<IReadOnlyList<DirectoryEntry>> SearchAsync(
        string? term,
        string? department,
        string? office,
        WorkerCategory? category,
        CancellationToken ct = default)
    {
        _session.Current();
        return _people.SearchAsync(term, department, office, category, ct);
    }

    public Task<DirectoryEntry?> DetailAsync(string adUserId, CancellationToken ct = default)
    {
        _session.Current();
        return _people.DetailAsync(adUserId, ct);
    }

    /// <summary>HR assigns one of the four categories; the one write the portal makes about a person.</summary>
    public Task AssignCategoryAsync(string adUserId, WorkerCategory category, CancellationToken ct = default)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            throw new HrRequiredException("Assigning a worker category");

        return _categories.AssignAsync(adUserId, category, actor.AdUserId, ct);
    }

    /// <summary>HR clears the category; absent is a valid state and no default is substituted (CON-009).</summary>
    public Task ClearCategoryAsync(string adUserId, CancellationToken ct = default)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            throw new HrRequiredException("Clearing a worker category");

        return _categories.ClearAsync(adUserId, actor.AdUserId, ct);
    }

    /// <summary>The category filter: absent is no filter, a value outside the four is refused (CON-001).</summary>
    public static bool TryParseCategory(string? text, out WorkerCategory? category)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            category = null;
            return true;
        }

        if (WorkerCategoryText.TryParse(text, out var parsed))
        {
            category = parsed;
            return true;
        }

        category = null;
        return false;
    }
}
