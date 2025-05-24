using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.DTOs
{
    internal class Classroom : Grade
    {
        public int classroomID { get; set; }
        public char SectionName { get; set; }

        public Classroom() { }
        public Classroom(int classroomid, char sectioname, int gradelevel)
        {
            classroomID = classroomid;
            SectionName = sectioname;
            GradeLevel = gradelevel;
        }
    }
}
