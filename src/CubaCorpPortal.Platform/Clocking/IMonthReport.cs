using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Clocking;

/// <summary>
/// INT-002 IMonthReport (COMP-003). The month view and the CSV export from the same read:
/// the eight columns in the FR-005 order, the Europe/Madrid month boundary, and
/// empty-not-zero for a missing clock-out (R004).
/// </summary>
public interface IMonthReport
{
    Task<MonthReport> MonthAsync(YearMonth month, CancellationToken ct = default);

    Task<string> ExportCsvAsync(YearMonth month, CancellationToken ct = default);
}
