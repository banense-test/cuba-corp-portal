namespace CubaCorpPortal.Directory;

/// <summary>
/// CLS-029 WorkerCategory - the closed four-value list (CON-001). Not configurable, no
/// screen creates or renames one, no fifth value without a Change Request. The value is
/// descriptive only: a directory column and a CSV column, never an access decision (CON-014).
/// </summary>
public enum WorkerCategory
{
    FullTime,
    PartTime,
    Contractor,
    Intern
}

/// <summary>The store and CSV spelling of the four values (TBL-004 ck_worker_category).</summary>
public static class WorkerCategoryText
{
    public static string ToText(WorkerCategory category) => category switch
    {
        WorkerCategory.FullTime => "Full-time",
        WorkerCategory.PartTime => "Part-time",
        WorkerCategory.Contractor => "Contractor",
        WorkerCategory.Intern => "Intern",
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, "Not one of the four worker categories (CON-001).")
    };

    public static bool TryParse(string? text, out WorkerCategory category)
    {
        switch (text)
        {
            case "Full-time": category = WorkerCategory.FullTime; return true;
            case "Part-time": category = WorkerCategory.PartTime; return true;
            case "Contractor": category = WorkerCategory.Contractor; return true;
            case "Intern": category = WorkerCategory.Intern; return true;
            default: category = default; return false;
        }
    }

    public static WorkerCategory Parse(string text)
        => TryParse(text, out var category)
            ? category
            : throw new ArgumentOutOfRangeException(nameof(text), text, "Not one of the four worker categories (CON-001).");
}
