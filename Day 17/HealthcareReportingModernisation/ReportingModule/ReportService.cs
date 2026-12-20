namespace HealthcareReporting.ReportingModule;

public sealed partial class ReportService
{
    private readonly ReportRepository _repository;

    public partial ReportService(ReportRepository repository);

    public ReportSummary CreateSummary()
    {
        List<ReportRecord> records = _repository.GetAll();
        return new ReportSummary(
            TotalRecords: records.Count,
            CriticalRecords: records.CriticalCount,
            AverageWaitMinutes: records.Count == 0 ? 0 : records.Average(r => r.WaitMinutes));
    }
}

public sealed record ReportSummary(
    int TotalRecords,
    int CriticalRecords,
    double AverageWaitMinutes);
