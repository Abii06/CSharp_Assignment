namespace HealthcareReporting.ReportingModule;

public sealed class ReportRepository
{
    private readonly List<ReportRecord> _records;

    public ReportRepository(IEnumerable<ReportRecord> records)
    {
        _records = records?.ToList()
            ?? throw new ArgumentNullException(nameof(records));
    }

    public List<ReportRecord> GetAll() => [.. _records];
}
