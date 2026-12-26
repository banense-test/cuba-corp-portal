namespace CubaCorpPortal.Directory;

/// <summary>
/// CLS-027 DirectoryEntry - one person as the screen shows them: the six AD-sourced
/// fields, read-only, plus the worker category joined from the one local link.
/// CON-002: no operation of this type changes an AD-sourced field.
/// R001: a field Active Directory holds empty is held empty - never filled from a copy.
/// </summary>
public sealed record DirectoryEntry
{
    public required string AdUserId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string JobTitle { get; init; } = string.Empty;

    public string Department { get; init; } = string.Empty;

    public string Office { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Extension { get; init; } = string.Empty;

    /// <summary>Null means no category is assigned - no default value is invented (CON-009).</summary>
    public WorkerCategory? Category { get; init; }
}
