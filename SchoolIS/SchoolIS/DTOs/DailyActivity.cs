using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.DTOs
{
    internal class DailyActivity : Classroom
    {
        public string Activity { get; set; }
        public string ReportedAt { get; set; }
        public ClassSubject Subject;
    }
}
