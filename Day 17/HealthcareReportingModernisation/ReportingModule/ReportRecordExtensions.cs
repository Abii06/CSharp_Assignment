namespace HealthcareReporting.ReportingModule;

public static class ReportRecordExtensions
{
    extension(IEnumerable<ReportRecord> records)
    {
        public int CriticalCount =>
            records.Count(record =>
                record.Severity.Equals("Critical", StringComparison.OrdinalIgnoreCase));

        public IEnumerable<ReportRecord> ForDepartment(string department) =>
            records.Where(record =>
                record.Department.Equals(department, StringComparison.OrdinalIgnoreCase));
    }
}
