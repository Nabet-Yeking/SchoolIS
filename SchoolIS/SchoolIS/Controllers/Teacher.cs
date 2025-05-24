using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using SchoolIS.DTOs;

namespace SchoolIS.Controllers
{
    internal sealed class Teacher : BasicInfo
    {
        /* Teacher has an account */
        public Account account;

        /* Constructor */
        public Teacher()
        {
            account = new Account();
        }

        /* Methods */
        //
        // Summary:
        //     Retrieve subjects that the teacher assigned for to teach.
        //
        // Exceptions:
        //   SqlException:
        //     Connection error.
        public List<TeachingClassroom> FetchTeacherTeachingSubjects()
        {
            List<TeachingClassroom> teachingClassrooms = new List<TeachingClassroom>();

            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlcmd = new SqlCommand();
                string query = "SELECT TeachingClassroom.classsubjectID," +
                    " ClassSubject.subjectName," +
                    " ClassSubject.gradelevel" +
                    " From TeachingClassroom" +
                    " JOIN ClassSubject" +
                    " ON TeachingClassroom.classsubjectID = ClassSubject.classsubjectID" +
                    " WHERE TeachingClassroom.employeeID = @tEmployeeID";

                sqlcmd.CommandText = query;
                sqlcmd.Parameters.AddWithValue("@tEmployeeID", ID.ToString());
                sqlcmd.Connection = sqlCon;
                var result = sqlcmd.ExecuteReader();

                if (result.HasRows)
                {
                    while (result.Read())
                    {
                        TeachingClassroom temp = new TeachingClassroom()
                        {
                            TeacherID = ID,
                            subjectID = new ClassSubject()
                            {
                                SubjectID = int.Parse(result["classsubjectID"].ToString()),
                                GradeLevel = int.Parse(result["gradelevel"].ToString()),
                                SubjectName = result["subjectName"].ToString()
                            }
                        };

                        teachingClassrooms.Add(temp);
                    }
                }

                sqlCon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return teachingClassrooms;
        }

        //
        // Summary:
        //     Retrieve teaching classrooms that the teacher teachs a given subject.
        //
        // Parameters:
        //   subjectID:
        //     Subject id that is one of from the teacher assigned subjects.
        public List<TeachingClassroom> FetchClassesForSubject(int subjectID)
        {
            List<TeachingClassroom> teachingClassrooms = new List<TeachingClassroom>();

            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlcmd = new SqlCommand();
                string query = "SELECT TeachingClassroom.classroomID," +
                    " Classroom.sectionName," +
                    " Classroom.gradelevel" +
                    " From TeachingClassroom" +
                    " JOIN Classroom" +
                    " ON TeachingClassroom.classroomID = Classroom.classroomID" +
                    " WHERE TeachingClassroom.employeeID = @tEmployeeID AND TeachingClassroom.classsubjectID = @tSubjectID";

                sqlcmd.CommandText = query;
                sqlcmd.Parameters.AddWithValue("@tSubjectID", subjectID);
                sqlcmd.Parameters.AddWithValue("@tEmployeeID", ID);
                sqlcmd.Connection = sqlCon;
                var result = sqlcmd.ExecuteReader();

                if (result.HasRows)
                {
                    while (result.Read())
                    {
                        TeachingClassroom temp = new TeachingClassroom()
                        {
                            TeacherID = ID,
                            classroomID = int.Parse(result["classroomID"].ToString()),
                            GradeLevel = int.Parse(result["gradelevel"].ToString()),
                            SectionName = result["sectionName"].ToString()[0]
                        };
                        teachingClassrooms.Add(temp);
                    }
                }

                sqlCon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return teachingClassrooms;
        }

        //
        // Summary:
        //     Retrieve students mark list with in a given classroom and subject.
        //
        // Parameters:
        //   subjectID:
        //     Subject id that the student marklist is retrieved based on.
        //   classroomID:
        //     classroom id that the student marklist is retrieved based on.
        public List<List<ClassroomStudent>> FetchClassStudentsMarkList(int subjectID, int classroomID)
        {
            List<List<ClassroomStudent>> ClassStudents = new List<List<ClassroomStudent>>();
            List<ClassroomStudent> StudentsThatHaveMark = new List<ClassroomStudent>();
            List<ClassroomStudent> StudentsWithNoMarkList = new List<ClassroomStudent>();

            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT StudentMarkList.classroomstudentID," +
                    " StudentMarkList.classsubjectID," +
                    " StudentMarkList.assesmentResult," +
                    " StudentMarkList.projectResult," +
                    " StudentMarkList.midExam," +
                    " StudentMarkList.finalExam," +
                    " Student.studentID," +
                    " Student.firstName," +
                    " Student.middleName," +
                    " Student.lastName" +
                    " From ClassroomStudent" +
                    " JOIN StudentMarkList" +
                    " ON ClassroomStudent.classroomstudentID = StudentMarkList.classroomstudentID" +
                    " JOIN Student" +
                    " ON ClassroomStudent.studentID = Student.studentID" +
                    " WHERE (ClassroomStudent.classroomID = @tClassroomID) AND" +
                    " (StudentMarkList.classsubjectID = @tSubjectID)";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tClassroomID", classroomID);
                sqlCmd.Parameters.AddWithValue("@tSubjectID", subjectID);
                sqlCmd.Connection = sqlCon;

                var result = sqlCmd.ExecuteReader();
                if (result.HasRows)
                {
                    while (result.Read())
                    {
                        ClassroomStudent classtemp = new ClassroomStudent(new List<StudentMarkList>());
                        StudentMarkList temp = new StudentMarkList();
                        classtemp.ID = Guid.Parse(result["studentID"].ToString());
                        classtemp.FirstName = result["firstName"].ToString();
                        classtemp.MiddleName = result["middleName"].ToString();
                        classtemp.LastName = result["lastName"].ToString();
                        classtemp.classroomstudentID = int.Parse(result["classroomstudentID"].ToString());
                        temp.ClassSubjectId = int.Parse(result["classsubjectID"].ToString());
                        temp.Assesment = float.Parse(result["assesmentResult"].ToString());
                        temp.Project = float.Parse(result["projectResult"].ToString());
                        temp.MidExam = float.Parse(result["midExam"].ToString());
                        temp.FinalExam = float.Parse(result["finalExam"].ToString());
                        classtemp.markList?.Add(temp);
                        StudentsThatHaveMark.Add(classtemp);
                    }
                }
                ClassStudents.Add(StudentsThatHaveMark);

                sqlCon.Close(); sqlCon.Open();
                query = "SELECT ClassroomStudent.classroomstudentID," +
                    " Student.studentID," +
                    " Student.firstName," +
                    " Student.middleName," +
                    " Student.lastName" +
                    " FROM ClassroomStudent" +
                    " JOIN Student" +
                    " ON ClassroomStudent.studentID = Student.studentID" +
                    " WHERE classroomID = @tClassroomID2 AND classroomstudentID" +
                    " NOT IN(" +
                    " SELECT classroomstudentID" +
                    " FROM StudentMarkList" +
                    " WHERE classsubjectID = @tSubjectID2" +
                    ");";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tClassroomID2", classroomID);
                sqlCmd.Parameters.AddWithValue("@tSubjectID2", subjectID);
                var response = sqlCmd.ExecuteReader();

                if (response.HasRows)
                {
                    while (response.Read())
                    {
                        ClassroomStudent temp = new(null);
                        temp.ID = Guid.Parse(response["studentID"].ToString());
                        temp.FirstName = response["firstName"].ToString();
                        temp.MiddleName = response["middleName"].ToString();
                        temp.LastName = response["lastName"].ToString();
                        temp.classroomstudentID = int.Parse(response["classroomstudentID"].ToString());
                        StudentsWithNoMarkList.Add(temp);
                    }
                }
                sqlCon.Close();
                ClassStudents.Add(StudentsWithNoMarkList);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return ClassStudents;
        }

        // Summary:
        //    Add or edit student marks in student mark list.
        //
        // Parameters:
        //   operation:
        //     Is the operation is update or delete?
        //   classroomstudentID:
        //     The student unique identifier.
        //   subjectID:
        //     Subject id which the student results on it are will add or update.
        //   marks:
        //     Student results on specific subject.
        public void InsertOrUpdateStudentMarkOnSubject(string operation, int classroomstudentID, int subjectID, decimal[] marks)
        {
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = string.Empty;

                if (operation.Equals("Update"))
                {
                    query = "UPDATE StudentMarkList " +
                        "SET assesmentResult = @tAssesment, projectResult = @tProject, midExam = @tMidExam, finalExam = @tFinalExam " +
                        "WHERE classroomstudentID = @tClassroomStudentID AND classsubjectID = @tClassSubjectID;";
                }
                else if (operation.Equals("Insert"))
                {
                    query = "INSERT INTO " +
                        "StudentMarkList(classroomstudentID, classsubjectID, assesmentResult, projectResult, midExam, finalExam) " +
                        "VALUES(@tClassroomStudentID, @tClassSubjectID, @tAssesment, @tProject, @tMidExam, @tFinalExam);";
                }

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tClassroomStudentID", classroomstudentID);
                sqlCmd.Parameters.AddWithValue("@tClassSubjectID", subjectID);
                sqlCmd.Parameters.AddWithValue("@tAssesment", marks?[0]);
                sqlCmd.Parameters.AddWithValue("@tProject", marks?[1]);
                sqlCmd.Parameters.AddWithValue("@tMidExam", marks?[2]);
                sqlCmd.Parameters.AddWithValue("@tFinalExam", marks?[3]);

                sqlCmd.Connection = sqlCon;
                var NumRowsAffected = sqlCmd.ExecuteNonQuery();
                sqlCon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }
        }

        //
        public List<Announcement>? GetAnnouncements() => new SharedBehaviours().GetAnnouncements();
    }
}