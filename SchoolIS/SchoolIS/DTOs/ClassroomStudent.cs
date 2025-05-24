using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.DTOs
{
    internal class ClassroomStudent : BasicInfo
    {
        public int classroomstudentID { get; set; }
        public int classroomID { get; set; }
        public List<StudentMarkList>? markList;

        public ClassroomStudent(List<StudentMarkList>? marklist)
        {
            markList = marklist;
        }
    }
}
