namespace CubaCorpPortal.News;

/// <summary>
/// The four news categories in use, and their text form (FR-008, FR-011). An unrecognised
/// value is refused by the web surface - never silently dropped.
/// </summary>
public static class NewsCategoryText
{
    public static string ToText(NewsCategory category) => category.ToString();

    public static bool TryParse(string? text, out NewsCategory category)
    {
        switch (text?.Trim())
        {
            case "General": category = NewsCategory.General; return true;
            case "HR": category = NewsCategory.HR; return true;
            case "IT": category = NewsCategory.IT; return true;
            case "Events": category = NewsCategory.Events; return true;
            default: category = default; return false;
        }
    }
}
