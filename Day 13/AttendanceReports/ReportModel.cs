using System;
using System.Collections.Generic;
using System.Text;


namespace AttendanceReports
{
    public partial class ReportModel
    {
        public void DisplayReport()
        {
            Console.WriteLine("===== ATTENDANCE REPORT =====");
            Console.WriteLine($"Student ID: {StudentId}");
            Console.WriteLine($"Student Name: {StudentName}");
            Console.WriteLine($"Attendance: {AttendancePercentage}%");
            Console.WriteLine($"Grade: {GradeBand}");
        }

        public void GenerateGrade()
        {
            GradeBand = AttendanceCalculator.GetGradeBand(AttendancePercentage);
        }
    }
}

