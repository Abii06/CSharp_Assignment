using System;
using System.Collections.Generic;
using System.Text;


namespace AttendanceReports
{
    public class AttendanceValidator
    {
        public static void ValidateAttendance(double percentage)
        {
            if (double.IsNaN(percentage))
            {
                throw new InvalidAttendanceException(
                    "Attendance percentage cannot be NaN.");
            }

            if (percentage < 0 || percentage > 100)
            {
                throw new InvalidAttendanceException(
                    "Attendance must be between 0 and 100.");
            }
        }

        public static double ParseAttendance(string input)
        {
            try
            {
                double percentage = double.Parse(input);

                ValidateAttendance(percentage);

                return percentage;
            }
            catch (InvalidAttendanceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidAttendanceException(
                    "Invalid attendance input. Please enter a number.",
                    ex);
            }
        }
    }
}

