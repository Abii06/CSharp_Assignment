using System;
using System.Collections.Generic;
using System.Text;


namespace AttendanceReports
{
    public class AttendanceCalculator
    {
        public static string GetGradeBand(double percentage)
        {
            return percentage switch
            {
                >= 90 and <= 100 => "Excellent",
                >= 75 and < 90 => "Good",
                >= 60 and < 75 => "Average",
                >= 0 and < 60 => "Poor",
                _ => "Invalid Percentage"
            };
        }
    }
}

