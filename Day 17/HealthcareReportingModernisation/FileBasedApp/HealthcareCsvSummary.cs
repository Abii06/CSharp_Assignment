#:property TargetFramework=net10.0
#:property LangVersion=14.0
#:property Nullable=enable

using System.Globalization;

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run --file HealthcareCsvSummary.cs -- <csv-path>");
    return;
}

string csvPath = args[0];

if (!File.Exists(csvPath))
{
    Console.Error.WriteLine($"CSV file not found: {csvPath}");
    Environment.ExitCode = 1;
    return;
}

try
{
    List<HealthcareRow> rows = CsvReader.Read(csvPath);
    if (rows.Count == 0)
    {
        Console.WriteLine("No report rows found.");
        return;
    }

    Console.WriteLine("HEALTHCARE REPORT SUMMARY");
    Console.WriteLine("-------------------------");
    Console.WriteLine($"Total records: {rows.Count}");
    Console.WriteLine($"Critical records: {rows.Count(row => row.Severity.Equals("Critical", StringComparison.OrdinalIgnoreCase))}");
    Console.WriteLine($"Average wait (minutes): {rows.Average(row => row.WaitMinutes):F1}");

    Console.WriteLine();
    Console.WriteLine("Records by department:");
    foreach (var group in rows.GroupBy(row => row.Department).OrderBy(group => group.Key))
    {
        Console.WriteLine($"- {group.Key}: {group.Count()}");
    }
}
catch (Exception ex) when (ex is IOException or FormatException or InvalidDataException)
{
    Console.Error.WriteLine($"Could not process CSV: {ex.Message}");
    Environment.ExitCode = 1;
}

public sealed record HealthcareRow(
    string RecordCode,
    string Department,
    DateOnly ReportDate,
    string Severity,
    int WaitMinutes);

public static class CsvReader
{
    public static List<HealthcareRow> Read(string path)
    {
        using var reader = new StreamReader(path);
        string? headerLine = reader.ReadLine();

        if (headerLine is null)
            throw new InvalidDataException("CSV file is empty.");

        string[] headers = ParseLine(headerLine);
        string[] expectedHeaders =
        [
            "RecordCode", "Department", "ReportDate", "Severity", "WaitMinutes"
        ];

        if (!headers.SequenceEqual(expectedHeaders, StringComparer.OrdinalIgnoreCase))
            throw new InvalidDataException(
                $"Expected headers: {string.Join(",", expectedHeaders)}");

        List<HealthcareRow> rows = [];
        int lineNumber = 1;

        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] values = ParseLine(line);
            if (values.Length != 5)
                throw new InvalidDataException($"Line {lineNumber} must contain 5 columns.");

            if (!DateOnly.TryParse(values[2], CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
                throw new FormatException($"Invalid report date on line {lineNumber}.");

            if (!int.TryParse(values[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int waitMinutes)
                || waitMinutes < 0)
                throw new FormatException($"Invalid wait minutes on line {lineNumber}.");

            rows.Add(new HealthcareRow(
                values[0],
                values[1],
                date,
                values[3],
                waitMinutes));
        }

        return rows;
    }

    // Handles commas and escaped double quotes inside quoted CSV fields.
    private static string[] ParseLine(string line)
    {
        List<string> fields = [];
        System.Text.StringBuilder field = new();
        bool insideQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char current = line[i];

            if (current == '"')
            {
                if (insideQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    field.Append('"');
                    i++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (current == ',' && !insideQuotes)
            {
                fields.Add(field.ToString().Trim());
                field.Clear();
            }
            else
            {
                field.Append(current);
            }
        }

        if (insideQuotes)
            throw new InvalidDataException("CSV contains an unclosed quoted field.");

        fields.Add(field.ToString().Trim());
        return [.. fields];
    }
}
