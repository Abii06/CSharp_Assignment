using System;
using System.Collections.Generic;
using System.Text;


namespace AttendanceReports
{
    public class InvalidAttendanceException : Exception
    {
        public InvalidAttendanceException(string message)
            : base(message)
        {
        }

        public InvalidAttendanceException(
            string message,
            Exception innerException)
            : base(message, innerException)
        {
        }
    }
}

