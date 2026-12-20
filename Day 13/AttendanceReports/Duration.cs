using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceReports
{
    public readonly struct Duration
    {
        public int Minutes { get; }

        public Duration(int minutes)
        {
            Minutes = minutes;
        }
    }
}