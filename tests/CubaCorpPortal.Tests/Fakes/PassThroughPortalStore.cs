using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Tests.Fakes;

/// <summary>
/// Runs the delegate as the open transaction and rolls it back when it throws, the way
/// PortalDataStore does. It records how many transactions were opened.
/// </summary>
public sealed class PassThroughPortalStore : IPortalStore
{
    public int TransactionsOpened { get; private set; }

    public List<string> Log { get; } = new();

    public IPortalSession Session => throw new NotSupportedException("the tests do not reach SQL.");

    public async Task<T> InTransactionAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken ct = default)
    {
        TransactionsOpened++;
        var result = await work(ct);
        Log.Add("commit");
        return result;
    }
}
