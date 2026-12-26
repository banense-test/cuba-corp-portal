namespace CubaCorpPortal.Directory;

/// <summary>
/// The connection and projection of the directory read. The attribute names are the AD
/// attributes the six displayed fields come from; they sit here rather than in the query
/// so the mapping is one named place.
/// </summary>
public sealed class LdapOptions
{
    public string? Host { get; set; }
    public int Port { get; set; } = 636;
    public bool UseSsl { get; set; } = true;
    public string SearchBase { get; set; } = string.Empty;
    public string? ServiceAccountDn { get; set; }
    public string? ServiceAccountPassword { get; set; }
    public int PageSize { get; set; } = 200;
    public int TimeLimitSeconds { get; set; } = 5;

    public string ObjectClassFilter { get; set; } = "user";
    public string AccountNameAttribute { get; set; } = "sAMAccountName";
    public string NameAttribute { get; set; } = "displayName";
    public string JobTitleAttribute { get; set; } = "title";
    public string DepartmentAttribute { get; set; } = "department";
    public string OfficeAttribute { get; set; } = "physicalDeliveryOfficeName";
    public string EmailAttribute { get; set; } = "mail";
    public string ExtensionAttribute { get; set; } = "telephoneNumber";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(SearchBase);
}
