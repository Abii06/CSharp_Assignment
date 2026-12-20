using System;
using System.Collections.Generic;
using System.Text;


namespace AttendanceReports
{
    public partial class ReportModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public double AttendancePercentage { get; set; }
        public string GradeBand { get; set; }
    }
}

