using CubaCorpPortal.Controllers;
using CubaCorpPortal.Directory;
using CubaCorpPortal.Platform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CubaCorpPortal.Pages;

/// <summary>
/// CLS-004 DirectoryPage - UC-010 (the search over Active Directory) and the HR-only
/// [Worker category] control of UC-011. The six AD-sourced fields render as text: no edit
/// form, no save action on them (CON-002).
/// </summary>
public class DirectoryModel : PageModel
{
    private readonly ISessionIdentity _session;
    private readonly IPersonLookup _people;
    private readonly ICategoryLink _categories;

    public DirectoryModel(ISessionIdentity session, IPersonLookup people, ICategoryLink categories)
    {
        _session = session;
        _people = people;
        _categories = categories;
    }

    public bool IsHr { get; private set; }

    public bool Unavailable { get; private set; }

    public string? Term { get; private set; }

    public string? Department { get; private set; }

    public string? Office { get; private set; }

    public WorkerCategory? ActiveCategory { get; private set; }

    public IReadOnlyList<DirectoryEntry> Entries { get; private set; } = Array.Empty<DirectoryEntry>();

    [TempData]
    public string? Message { get; set; }

    public string OrDash(string? value) => string.IsNullOrWhiteSpace(value) ? "\u2014" : value;

    public string CategoryText(WorkerCategory? category)
        => category is null ? "\u2014" : WorkerCategoryText.ToText(category.Value);

    public async Task OnGetAsync(
        string? term, string? department, string? office, string? category, bool manage, CancellationToken ct)
    {
        var actor = _session.Current();
        IsHr = actor.IsHr;
        Term = term;
        Department = department;
        Office = office;

        if (!DirectoryController.TryParseCategory(category, out var filter))
        {
            Message = "Not one of the four worker categories (CON-001).";
            return;
        }

        ActiveCategory = filter;

        try
        {
            Entries = await _people.SearchAsync(term, department, office, filter, ct);
        }
        catch (DirectoryUnavailableException)
        {
            Unavailable = true;
        }
    }

    public async Task<IActionResult> OnPostSetCategoryAsync(string adUserId, string? category, CancellationToken ct)
    {
        var actor = _session.Current();
        if (!actor.IsHr)
            return Forbid();

        if (string.IsNullOrWhiteSpace(category))
        {
            await _categories.ClearAsync(adUserId, actor.AdUserId, ct);
            return RedirectToPage();
        }

        if (!WorkerCategoryText.TryParse(category, out var parsed))
        {
            Message = "Not one of the four worker categories (CON-001).";
            return RedirectToPage();
        }

        await _categories.AssignAsync(adUserId, parsed, actor.AdUserId, ct);
        return RedirectToPage();
    }
}
