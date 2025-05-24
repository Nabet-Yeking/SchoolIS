using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.DTOs
{
    internal class StudentMarkList : ClassSubject
    {
        public int ClassSubjectId { get; set; }
        public float Assesment { get; set; }
        public float Project { get; set; }
        public float MidExam { get; set; }
        public float FinalExam { get; set; }
    }
}
