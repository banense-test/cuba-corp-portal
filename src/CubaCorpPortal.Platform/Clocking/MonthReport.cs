using CubaCorpPortal.Platform;

namespace CubaCorpPortal.Clocking;

/// <summary>CLS-024 MonthReport - one calendar month in Europe/Madrid and its ordered rows.</summary>
public sealed record MonthReport
{
    public required YearMonth Month { get; init; }
    public required DateTimeOffset FromUtc { get; init; }
    public required DateTimeOffset ToUtc { get; init; }
    public required IReadOnlyList<ReportRow> Rows { get; init; }
}

/// <summary>
/// CLS-025 ReportRow - the eight cells of FR-005, in this order and not re-orderable.
/// ClockOut and HoursWorked are EMPTY when the clock-out is missing - never a zero.
/// </summary>
public sealed record ReportRow
{
    public required string EmployeeId { get; init; }
    public required string FullName { get; init; }
    public required string WorkerCategory { get; init; }
    public required string Date { get; init; }
    public required string ClockIn { get; init; }
    public required string ClockOut { get; init; }
    public required string HoursWorked { get; init; }
    public required string Corrected { get; init; }

    public IReadOnlyList<string> Cells => new[]
    {
        EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected
    };
}
