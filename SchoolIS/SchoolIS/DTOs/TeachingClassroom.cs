using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.DTOs
{
    internal class TeachingClassroom : Classroom
    {
        /* Data Members */
        public int TeachingClassroomID { get; set; }
        public Guid TeacherID { get; set; }
        public ClassSubject subjectID;

        /* Constructors */
    }
}
