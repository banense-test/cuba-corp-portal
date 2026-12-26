namespace CubaCorpPortal.Directory;

/// <summary>
/// Active Directory could not be read. CON-002: there is no local copy to fall back on,
/// so the caller states that the directory cannot be read now (UC-010 A2, UC-003 A3).
/// </summary>
public sealed class DirectoryUnavailableException : Exception
{
    public DirectoryUnavailableException(string message, Exception? inner = null)
        : base(message, inner)
    {
    }
}
