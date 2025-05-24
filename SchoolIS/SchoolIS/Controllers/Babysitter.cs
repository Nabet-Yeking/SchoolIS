using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using SchoolIS.DTOs;

namespace SchoolIS.Controllers
{
    internal sealed class Babysitter : BasicInfo
    {
        /* Data Members */
        public Account account;

        /* Constructors */
        public Babysitter()
        {
            account = new Account();
        }

        /* Methods */
        //
        // Summary:
        //     Retrieve babysitter assigned classrooms.
        public List<Classroom> GetBabysitterAssignedClassroom()
        {
            List<Classroom> classrooms = new List<Classroom>();
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT " +
                    "Classroom.sectionName," +
                    "Classroom.gradelevel," +
                    "BabysitterClassroom.classroomID " +
                    "FROM BabysitterClassroom " +
                    "JOIN Classroom " +
                    "ON BabysitterClassroom.classroomID = Classroom.classroomID " +
                    "WHERE " +
                    "BabysitterClassroom.employeeID = @tEmpID";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tEmpID", ID);
                sqlCmd.Connection = sqlCon;

                var res = sqlCmd.ExecuteReader();
                if (res.HasRows)
                {
                    while (res.Read())
                    {
                        Classroom temp = new Classroom()
                        {
                            SectionName = res["sectionName"].ToString()[0],
                            GradeLevel = int.Parse(res["gradelevel"].ToString()),
                            classroomID = int.Parse(res["classroomID"].ToString())
                        };
                        classrooms.Add(temp);
                    }
                }

                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return classrooms;
        }

        //
        // Summary:
        //     Retrieve babysitter assigned specific classroom students.
        //
        // Parameters:
        //   classroomID:
        //     A given classroom id.
        public List<ClassroomStudent> GetClassroomStudents(int classroomID)
        {
            List<ClassroomStudent> classroomstudents = new List<ClassroomStudent>();
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT Student.firstName," +
                    " Student.middleName," +
                    " Student.lastName," +
                    " ClassroomStudent.classroomstudentID" +
                    " FROM ClassroomStudent" +
                    " JOIN Student" +
                    " ON ClassroomStudent.studentID = Student.studentID" +
                    " WHERE ClassroomStudent.classroomID = @tClassroomID";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tClassroomID", classroomID);
                sqlCmd.Connection = sqlCon;

                var res = sqlCmd.ExecuteReader();
                if (res.HasRows)
                {
                    while (res.Read())
                    {
                        ClassroomStudent temp = new ClassroomStudent(null)
                        {
                            classroomstudentID = int.Parse(res["classroomstudentID"].ToString()),
                            FirstName = res["firstName"].ToString(),
                            MiddleName = res["middleName"].ToString(),
                            LastName = res["lastName"].ToString()
                        };
                        classroomstudents.Add(temp);
                    }
                }

                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return classroomstudents;
        }

        //
        // Summary:
        //     Retrieve daily activity for babysitter assigned specific classroom.
        //
        // Parameters:
        //   classroomID:
        //     A given classroom id.
        public (List<DailyActivity>?, List<ClassSubject>?) GetDailyActivity(int classroomID)
        {
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string CurrentDate = DateTime.Now.ToString("MM/dd/yyyy");
                List<ClassSubject> SubjectsWithNoActivity = new List<ClassSubject>();
                List<DailyActivity> SubjectsWithActivity = new List<DailyActivity>();

                string query = "SELECT" +
                    " StudentDailyActivity.activity," +
                    " StudentDailyActivity.subjectID," +
                    " StudentDailyActivity.reportedAt," +
                    " ClassSubject.subjectName," +
                    " ClassSubject.classsubjectID" +
                    " FROM StudentDailyActivity" +
                    " JOIN ClassSubject" +
                    " ON StudentDailyActivity.subjectID = ClassSubject.classsubjectID" +
                    " WHERE StudentDailyActivity.classroomID = @tClassroomID" +
                    " AND CAST(StudentDailyActivity.reportedAt AS DATE) = @tDate;";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tClassroomID", classroomID);
                sqlCmd.Parameters.AddWithValue("@tDate", CurrentDate);
                sqlCmd.Connection = sqlCon;

                var res = sqlCmd.ExecuteReader();
                if (res.HasRows)
                {
                    while (res.Read())
                    {
                        DailyActivity temp = new DailyActivity()
                        {
                            Activity = res["activity"].ToString(),
                            ReportedAt = res["reportedAt"].ToString(),
                            Subject = new ClassSubject()
                            {
                                SubjectID = int.Parse(res["classsubjectID"].ToString()),
                                SubjectName = res["subjectName"].ToString()
                            }
                        };
                        SubjectsWithActivity.Add(temp);
                    }
                }

                sqlCon.Close(); sqlCon.Open();
                query = "SELECT" +
                    " ClassSubject.classsubjectID," +
                    " ClassSubject.subjectName" +
                    " FROM Classroom" +
                    " JOIN ClassSubject" +
                    " ON Classroom.gradelevel = ClassSubject.gradelevel" +
                    " WHERE Classroom.classroomID = @tClassroomID2" +
                    " AND ClassSubject.classsubjectID" +
                    " NOT IN(" +
                    " SELECT subjectID" +
                    " FROM StudentDailyActivity" +
                    " WHERE classroomID = @tClassroomID3" +
                    " AND CAST(reportedAt AS DATE) = @tDate2" +
                    ")" +
                    "";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tClassroomID2", classroomID);
                sqlCmd.Parameters.AddWithValue("@tClassroomID3", classroomID);
                sqlCmd.Parameters.AddWithValue("@tDate2", CurrentDate);
                res.Close();
                res = sqlCmd.ExecuteReader();

                if (res.HasRows)
                {
                    while (res.Read())
                    {
                        ClassSubject sub = new ClassSubject()
                        {
                            SubjectID = int.Parse(res["classsubjectID"].ToString()),
                            SubjectName = res["subjectName"].ToString()
                        };
                        SubjectsWithNoActivity.Add(sub);
                    }
                }
                sqlCon.Close();
                return (SubjectsWithActivity, SubjectsWithNoActivity);
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return (null, null);
        }

        //
        // Summary:
        //     Add or update daily activity for or of babysitter assigned specific classroom.
        //
        // Parameters:
        //   classroomID:
        //     A given classroom id.
        //   opCode:
        //     Is the operation is update or delete?
        //   subjectID:
        //     Subject which activity add for.
        //   reDate:
        //     Date of the activity.
        //   activity:
        //     Descripition.
        public bool AddAndUpdateActivity(string opCode, int clasroomId, int subjectID, string reDate, string activity)
        {
            bool status = false;

            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "--";

                if (opCode == ConstantLiterals.STUDENT_MARK_INSERT_LABEL_TAG)
                {
                    query = "INSERT INTO" +
                        " StudentDailyActivity(classroomID, subjectID, activity)" +
                        " VALUES(@tCID, @tSID, @tAID);";
                }
                else if (opCode == ConstantLiterals.STUDENT_MARK_UPDATE_LABEL_TAG)
                {
                    query = "UPDATE StudentDailyActivity" +
                        " SET activity = @tAID" +
                        " WHERE (classroomID = @tCID AND subjectID = @tSID)" +
                        " AND CAST(reportedAt AS DATE) = CAST(@tD AS DATE)";
                }

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tD", reDate);
                sqlCmd.Parameters.AddWithValue("@tCID", clasroomId);
                sqlCmd.Parameters.AddWithValue("@tSID", subjectID);
                sqlCmd.Parameters.AddWithValue("@tAID", activity);
                sqlCmd.Connection = sqlCon;

                var affectedRows = sqlCmd.ExecuteNonQuery();
                if (affectedRows > 0) { status = true; }
                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return status;
        }

        //
        public List<Announcement>? GetAnnouncements() => new SharedBehaviours().GetAnnouncements();
    }
}