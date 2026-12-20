
using System;
using AttendanceReports;
using Microsoft.Extensions.Logging;

class Program
{
    static void Main(string[] args)
    {
        // TASK 1: Record and Readonly Struct Equality

        Console.WriteLine("===== EQUALITY =====");

        AttendanceRecord record1 = new AttendanceRecord(
            101, "Abi", new DateOnly(2026, 12, 2),
            new Duration(120), 95.5);

        AttendanceRecord record2 = new AttendanceRecord(
            101, "Abi", new DateOnly(2026, 12, 2),
            new Duration(120), 95.5);

        AttendanceRecord record3 = new AttendanceRecord(
            102, "Arun", new DateOnly(2026, 12, 2),
            new Duration(90), 75.0);

        Console.WriteLine("Record 1 == Record 2: " + (record1 == record2));
        Console.WriteLine("Record 1 == Record 3: " + (record1 == record3));

        Duration duration1 = new Duration(120);
        Duration duration2 = new Duration(120);
        Duration duration3 = new Duration(90);

        Console.WriteLine("Duration 1 Equals Duration 2: " +
            duration1.Equals(duration2));

        Console.WriteLine("Duration 1 Equals Duration 3: " +
            duration1.Equals(duration3));


        // TASK 2: Switch Expression and Relational Patterns

        Console.WriteLine("\n===== ATTENDANCE GRADES =====");

        double[] percentages = { 95, 85, 65, 40, 110 };

        foreach (double percentage in percentages)
        {
            string grade = AttendanceCalculator.GetGradeBand(percentage);

            Console.WriteLine($"{percentage}% - {grade}");
        }


        // TASK 3: Partial Class and Report Generation

        Console.WriteLine("\n===== REPORT GENERATION =====");

        ReportModel report = new ReportModel
        {
            StudentId = 101,
            StudentName = "Abi",
            AttendancePercentage = 95.5
        };

        report.GenerateGrade();
        report.DisplayReport();


        // TASK 4: Custom Exceptions and ILogger

        Console.WriteLine("\n===== VALIDATION AND LOGGING =====");

        using ILoggerFactory loggerFactory =
            LoggerFactory.Create(builder => builder.AddConsole());

        ILogger<AttendanceLogger> logger =
            loggerFactory.CreateLogger<AttendanceLogger>();

        AttendanceLogger attendanceLogger =
            new AttendanceLogger(logger);

        // Valid attendance
        attendanceLogger.ProcessAttendance("95.5");

        // Invalid attendance percentage
        attendanceLogger.ProcessAttendance("120");

        // Invalid input format
        attendanceLogger.ProcessAttendance("abc");

        // Demonstrating inner exception
        try
        {
            AttendanceValidator.ParseAttendance("abc");
        }
        catch (InvalidAttendanceException ex)
        {
            Console.WriteLine("Custom Exception: " + ex.Message);

            Console.WriteLine("Inner Exception: " +
                ex.InnerException?.GetType().Name);
        }


        // TASK 5: Covariance and Contravariance

        Console.WriteLine("\n===== VARIANCE =====");

        Variance.DemonstrateCovariance();

        Variance.DemonstrateContravariance();
    }
}
