using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.DTOs
{
    internal class Grade
    {
        /* Data Member */
        public int GradeLevel { get; set; }

        /* Constructors */
        public Grade() { }
        public Grade(int gradeLevel)
        {
            GradeLevel = gradeLevel;
        }
    }
}
