namespace HealthcareReporting.ReportingModule;

public sealed partial class ReportService
{
    public partial ReportService(ReportRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }
}
