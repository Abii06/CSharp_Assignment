namespace HealthcareReporting.ReportingModule;

public sealed class ReportRecord
{
    public string RecordCode { get; init; } = string.Empty;

    public string Department
    {
        get;
        set => field = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Department is required.", nameof(value))
            : value.Trim();
    } = string.Empty;

    public DateOnly ReportDate { get; init; }

    public string Severity
    {
        get;
        set => field = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Severity is required.", nameof(value))
            : value.Trim();
    } = string.Empty;

    public int WaitMinutes { get; init; }
}
