using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SchoolIS.DTOs;

namespace SchoolIS.Controllers
{
    internal sealed class Student : BasicInfo
    {
        /* Data Members Of Student */
        public Account account;
        public StudentParent? Parent;

        /* Constructor */
        public Student()
        {
            account = new Account();
            Parent = new StudentParent();
        }

        /* Methods */
        //
        // Summary:
        //     Retrieve a given student results on student assigned grade level subjects.
        //
        // Parameters:
        //   studentID:
        //     To get student classroom-student-ID using studentID and
        //     classroom-student-ID will used to retrieve marks.
        public List<StudentMarkList> GetStudentGradeOnSubjects(Guid studentID)
        {
            List<StudentMarkList> studentMarkLists = new List<StudentMarkList>();
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT ClassSubject.subjectName," +
                    " StudentMarkList.assesmentResult," +
                    " StudentMarkList.projectResult," +
                    " StudentMarkList.midExam," +
                    " StudentMarkList.finalExam" +
                    " FROM ClassroomStudent" +
                    " JOIN Classroom" +
                    " ON ClassroomStudent.classroomID = Classroom.classroomID" +
                    " JOIN ClassSubject" +
                    " ON Classroom.gradelevel = ClassSubject.gradelevel" +
                    " JOIN StudentMarkList" +
                    " ON ClassroomStudent.classroomstudentID = StudentMarkList.classroomstudentID" +
                    " AND ClassSubject.classsubjectID = StudentMarkList.classsubjectID" +
                    " WHERE ClassroomStudent.studentID = @tStudentID;";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tStudentID", studentID);
                sqlCmd.Connection = sqlCon;

                var res = sqlCmd.ExecuteReader();
                if (res.HasRows)
                {
                    while (res.Read())
                    {
                        StudentMarkList temp = new StudentMarkList
                        {
                            SubjectName = res["subjectName"].ToString(),
                            Assesment = float.Parse(res["assesmentResult"].ToString()),
                            Project = float.Parse(res["projectResult"].ToString()),
                            MidExam = float.Parse(res["midExam"].ToString()),
                            FinalExam = float.Parse(res["finalExam"].ToString())
                        };
                        studentMarkLists.Add(temp);
                    }
                }

                sqlCon.Close();
            }
            catch (SqlException EX)
            {
                MessageBox.Show(EX.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE);
            }

            return studentMarkLists;
        }

        //
        // Summary:
        //     Retrieve classroom which the student is assigned.
        //
        // Parameters:
        //   studentID:
        //     The student unique identifier.
        public string GetStudentClassroom(Guid studentID)
        {
            string classroom = string.Empty;
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT Classroom.sectionName," +
                    " Classroom.gradelevel" +
                    " FROM ClassroomStudent" +
                    " JOIN Classroom" +
                    " ON ClassroomStudent.classroomID = Classroom.classroomID" +
                    " WHERE ClassroomStudent.studentID = @tStudentID";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tStudentID", studentID.ToString());
                sqlCmd.Connection = sqlCon;

                var res = sqlCmd.ExecuteReader();
                if (res.HasRows)
                {
                    if (res.Read())
                    {
                        classroom = $"{res["gradelevel"].ToString()} {res["sectionName"].ToString()}";
                    }
                }

                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return classroom;
        }

        //
        // Summary:
        //     Retrieve activities on the day for student assigned grade level subjects.
        public List<DailyActivity>? GetActivity()
        {
            List<DailyActivity>? activityList = null;
            try
            {
                string classroom = GetStudentClassroom(ID);
                if (classroom != string.Empty)
                {
                    SqlConnection sqlCon = new DbConnection().OpenConnection();
                    SqlCommand sqlCmd = new SqlCommand();
                    activityList = new List<DailyActivity>();

                    string query = "SELECT" +
                        " StudentDailyActivity.activity," +
                        " StudentDailyActivity.reportedAt," +
                        " ClassSubject.subjectName" +
                        " FROM Classroom" +
                        " JOIN StudentDailyActivity" +
                        " ON Classroom.classroomID = StudentDailyActivity.classroomID " +
                        " AND CAST(StudentDailyActivity.reportedAt AS DATE ) = @tDate" +
                        " JOIN ClassSubject" +
                        " ON StudentDailyActivity.subjectID = ClassSubject.classsubjectID" +
                        " WHERE" +
                        " Classroom.sectionName = @tSec" +
                        " AND Classroom.gradelevel = @tGrade";

                    sqlCmd.CommandText = query;
                    sqlCmd.Parameters.AddWithValue("@tDate", DateTime.Now.Date.ToString("MM/dd/yyyy"));
                    sqlCmd.Parameters.AddWithValue("@tSec", classroom[2].ToString());
                    sqlCmd.Parameters.AddWithValue("@tGrade", int.Parse(classroom[0].ToString()));
                    sqlCmd.Connection = sqlCon;

                    var res = sqlCmd.ExecuteReader();
                    if (res.HasRows)
                    {
                        while (res.Read())
                        {
                            DailyActivity tempAct = new DailyActivity()
                            {
                                Activity = res["activity"].ToString(),
                                ReportedAt = res["reportedAt"].ToString(),
                                Subject = new ClassSubject()
                                {
                                    SubjectName = res["subjectName"].ToString()
                                }
                            };
                            activityList.Add(tempAct);
                        }
                    }
                    sqlCon.Close();
                }
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return activityList;
        }

        //
        public List<Announcement>? GetAnnouncements() => new SharedBehaviours().GetAnnouncements();
    }
}