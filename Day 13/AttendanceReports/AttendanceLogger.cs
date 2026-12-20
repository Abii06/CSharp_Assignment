using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;

namespace AttendanceReports
{
    public class AttendanceLogger
    {
        private readonly ILogger<AttendanceLogger> _logger;

        public AttendanceLogger(
            ILogger<AttendanceLogger> logger)
        {
            _logger = logger;
        }

        public void ProcessAttendance(string input)
        {
            try
            {
                double percentage =
                    AttendanceValidator.ParseAttendance(input);

                _logger.LogInformation(
                    "Attendance processed successfully: {Percentage}%",
                    percentage);
            }
            catch (InvalidAttendanceException ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to process attendance: {Message}",
                    ex.Message);
            }
        }
    }
}

