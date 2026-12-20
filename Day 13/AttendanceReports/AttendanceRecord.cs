using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceReports
{
    public record AttendanceRecord(
        int StudentId,
        string StudentName,
        DateOnly Date,
        Duration Duration,
        double AttendancePercentage
    );
}

