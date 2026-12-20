namespace HealthcareReporting.ReportingModule;

public static class ReportCollections
{
    public static readonly string[] CsvHeaders =
    [
        "RecordCode",
        "Department",
        "ReportDate",
        "Severity",
        "WaitMinutes"
    ];

    public static List<ReportRecord> CreateSampleRecords() =>
    [
        new()
        {
            RecordCode = "R-1001",
            Department = "Emergency",
            ReportDate = new DateOnly(2026, 12, 1),
            Severity = "Critical",
            WaitMinutes = 12
        },
        new()
        {
            RecordCode = "R-1002",
            Department = "Cardiology",
            ReportDate = new DateOnly(2026, 12, 1),
            Severity = "Routine",
            WaitMinutes = 25
        }
    ];
}
