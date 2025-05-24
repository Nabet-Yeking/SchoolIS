using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.DTOs
{
    internal class ClassSubject : Grade
    {
        /* Data Members */
        public int SubjectID { get; set; }
        public string SubjectName { get; set; }
        public string Description { get; set; }

        /* Constructors */
        public ClassSubject()
        {
            SubjectName = string.Empty;
            Description = string.Empty;
        }

        public ClassSubject(int subjectid, string subjectname, string description, int gradelevel)
        {
            SubjectID = subjectid;
            SubjectName = subjectname;
            Description = description;
            GradeLevel = gradelevel;
        }
    }
}
