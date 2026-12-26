using System.DirectoryServices.Protocols;
using System.Net;

namespace CubaCorpPortal.Directory;

/// <summary>
/// CLS-031 LdapPersonDirectory - the only adapter over Active Directory. Stateless:
/// no cache, no local copy, no write operation (CON-002). One query per search,
/// filtered server-side, projected to the six attributes and paged (NFR-002, R006).
/// </summary>
public sealed class LdapPersonDirectory : IPersonDirectory
{
    private readonly LdapOptions _options;

    public LdapPersonDirectory(LdapOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
    }

    public Task<IReadOnlyList<DirectoryEntry>> SearchAsync(
        string? term,
        string? department,
        string? office,
        CancellationToken ct = default)
    {
        var clauses = new List<string> { $"(objectClass={_options.ObjectClassFilter})" };

        if (!string.IsNullOrWhiteSpace(term))
        {
            var value = Escape(term.Trim());
            clauses.Add($"(|({_options.NameAttribute}=*{value}*)({_options.AccountNameAttribute}=*{value}*))");
        }

        if (!string.IsNullOrWhiteSpace(department))
            clauses.Add($"({_options.DepartmentAttribute}=*{Escape(department.Trim())}*)");

        if (!string.IsNullOrWhiteSpace(office))
            clauses.Add($"({_options.OfficeAttribute}=*{Escape(office.Trim())}*)");

        var filter = "(&" + string.Concat(clauses) + ")";

        return Task.Run<IReadOnlyList<DirectoryEntry>>(() =>
        {
            var entries = Send(filter, Projection(), ct);
            return entries.Select(ToEntry).ToList();
        }, ct);
    }

    public Task<DirectoryEntry?> ReadAsync(string adUserId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(adUserId))
            return Task.FromResult<DirectoryEntry?>(null);

        var filter = $"(&(objectClass={_options.ObjectClassFilter})({_options.AccountNameAttribute}={Escape(adUserId)}))";

        return Task.Run<DirectoryEntry?>(() =>
        {
            var entries = Send(filter, Projection(), ct);
            return entries.Count == 0 ? null : ToEntry(entries[0]);
        }, ct);
    }

    public Task<IReadOnlyDictionary<string, string>> ResolveNamesAsync(
        IReadOnlyCollection<string> adUserIds,
        CancellationToken ct = default)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        if (adUserIds.Count == 0)
            return Task.FromResult<IReadOnlyDictionary<string, string>>(result);

        var ids = adUserIds.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct(StringComparer.Ordinal).ToList();
        var or = string.Concat(ids.Select(id => $"({_options.AccountNameAttribute}={Escape(id)})"));
        var filter = $"(&(objectClass={_options.ObjectClassFilter})(|{or}))";

        return Task.Run<IReadOnlyDictionary<string, string>>(() =>
        {
            var entries = Send(filter, new[] { _options.AccountNameAttribute, _options.NameAttribute }, ct);
            foreach (var entry in entries)
            {
                var id = ReadAttribute(entry, _options.AccountNameAttribute);
                if (string.IsNullOrEmpty(id))
                    continue;

                var name = ReadAttribute(entry, _options.NameAttribute);
                result[id] = string.IsNullOrEmpty(name) ? id : name;
            }

            return result;
        }, ct);
    }

    private string[] Projection() => new[]
    {
        _options.AccountNameAttribute,
        _options.NameAttribute,
        _options.JobTitleAttribute,
        _options.DepartmentAttribute,
        _options.OfficeAttribute,
        _options.EmailAttribute,
        _options.ExtensionAttribute
    };

    private List<SearchResultEntry> Send(string filter, string[] attributes, CancellationToken ct)
    {
        try
        {
            using var connection = new LdapConnection(new LdapDirectoryIdentifier(_options.Host!, _options.Port));
            connection.SessionOptions.ProtocolVersion = 3;
            connection.SessionOptions.SecureSocketLayer = _options.UseSsl;

            if (!string.IsNullOrEmpty(_options.ServiceAccountDn))
            {
                connection.AuthType = AuthType.Basic;
                connection.Bind(new NetworkCredential(_options.ServiceAccountDn, _options.ServiceAccountPassword));
            }

            var results = new List<SearchResultEntry>();
            byte[]? cookie = null;

            do
            {
                ct.ThrowIfCancellationRequested();

                var request = new SearchRequest(_options.SearchBase, filter, SearchScope.Subtree, attributes)
                {
                    TimeLimit = TimeSpan.FromSeconds(_options.TimeLimitSeconds)
                };

                var pageControl = new PageResultRequestControl(_options.PageSize);
                if (cookie is not null)
                    pageControl.Cookie = cookie;
                request.Controls.Add(pageControl);

                var response = (SearchResponse)connection.SendRequest(request);
                foreach (SearchResultEntry entry in response.Entries)
                    results.Add(entry);

                cookie = response.Controls
                    .OfType<PageResultResponseControl>()
                    .Select(control => control.Cookie)
                    .FirstOrDefault(value => value is { Length: > 0 });
            }
            while (cookie is not null);

            return results;
        }
        catch (LdapException ex)
        {
            // CON-002: no local copy exists to fall back on - the caller states that the
            // directory cannot be read now (UC-010 A2).
            throw new DirectoryUnavailableException("Active Directory could not be read (CON-002).", ex);
        }
    }

    private DirectoryEntry ToEntry(SearchResultEntry entry) => new()
    {
        AdUserId = ReadAttribute(entry, _options.AccountNameAttribute),
        Name = ReadAttribute(entry, _options.NameAttribute),
        JobTitle = ReadAttribute(entry, _options.JobTitleAttribute),
        Department = ReadAttribute(entry, _options.DepartmentAttribute),
        Office = ReadAttribute(entry, _options.OfficeAttribute),
        Email = ReadAttribute(entry, _options.EmailAttribute),
        Extension = ReadAttribute(entry, _options.ExtensionAttribute)
    };

    private static string ReadAttribute(SearchResultEntry entry, string attribute)
    {
        var values = entry.Attributes[attribute]?.GetValues(typeof(string));
        if (values is null || values.Length == 0)
            return string.Empty;

        return values[0] as string ?? Convert.ToString(values[0], System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
    }

    private static string Escape(string value)
        => value
            .Replace("\\", "\\5c", StringComparison.Ordinal)
            .Replace("(", "\\28", StringComparison.Ordinal)
            .Replace(")", "\\29", StringComparison.Ordinal)
            .Replace("*", "\\2a", StringComparison.Ordinal)
            .Replace("\u0000", "\\00", StringComparison.Ordinal);
}
