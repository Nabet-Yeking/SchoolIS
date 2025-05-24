using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Data.SqlTypes;
using SchoolIS.DTOs;

namespace SchoolIS.Controllers
{
    internal sealed class Admin : BasicInfo
    {
        /* Data Members Of Admin Class */
        public Account account;

        /* Constructor */
        public Admin()
        {
            account = new Account();
        }

        /* Member Methods */
        //
        // Summary:
        //     Retrieve all type of users basic information.
        public (List<MinimizedBasicInfo>?, List<Classroom>?, int, int) FetchAllUserInformation()
        {
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                List<MinimizedBasicInfo> objectListAdapters = new List<MinimizedBasicInfo>();
                List<MinimizedBasicInfo> TeacherTemp = new List<MinimizedBasicInfo>();
                List<MinimizedBasicInfo> AdminTemp = new List<MinimizedBasicInfo>();
                List<MinimizedBasicInfo> BabysitterTemp = new List<MinimizedBasicInfo>();
                List<Classroom> classrooms = new List<Classroom>();
                SqlCommand cmd = new SqlCommand();
                int noMaleStaff = 0, noFemaleStaff = 0;

                string query = "SELECT * FROM Employee";
                cmd.CommandText = query;
                cmd.Connection = sqlCon;
                var result = cmd.ExecuteReader();
                MinimizedBasicInfo obAdb;

                if (result.HasRows)
                {
                    while (result.Read())
                    {
                        obAdb = new MinimizedBasicInfo(Guid.Parse(result["employeeID"].ToString()), result["firstName"].ToString(),
                            result["middleName"].ToString(), result["lastName"].ToString(), result["gender"].ToString(), result["role_"].ToString());

                        if (obAdb.Role == ConstantLiterals.TEACHER) { TeacherTemp.Add(obAdb); }
                        else if (obAdb.Role == ConstantLiterals.BABYSITTER) { BabysitterTemp.Add(obAdb); }
                        else if (obAdb.Role == ConstantLiterals.ADMIN) { AdminTemp.Add(obAdb); }

                        if (obAdb.Gender == "Female") { noFemaleStaff++; }
                        else if (obAdb.Gender == "Male") { noMaleStaff++; }
                    }

                    TeacherTemp.ForEach(userObj => { objectListAdapters.Add(userObj); });
                    AdminTemp.ForEach(userObj => { objectListAdapters.Add(userObj); });
                    BabysitterTemp.ForEach(userObj => { objectListAdapters.Add(userObj); });
                }

                sqlCon.Close(); sqlCon.Open();
                query = "SELECT * FROM Student";
                cmd.CommandText = query;
                result.Close();
                result = cmd.ExecuteReader();

                if (result.HasRows)
                {
                    while (result.Read())
                    {
                        obAdb = new MinimizedBasicInfo(Guid.Parse(result["studentID"].ToString()), result["firstName"].ToString(), result["middleName"].ToString(),
                            result["lastName"].ToString(), result["gender"].ToString(), ConstantLiterals.STUDENT);
                        objectListAdapters.Add(obAdb);
                    }
                }

                sqlCon.Close(); sqlCon.Open();
                query = "SELECT * FROM StudentParent";
                cmd.CommandText = query;
                result.Close();
                result = cmd.ExecuteReader();

                if (result.HasRows)
                {
                    while (result.Read())
                    {
                        obAdb = new MinimizedBasicInfo(Guid.Parse(result["parentID"].ToString()), result["firstName"].ToString(), result["middleName"].ToString(),
                            result["lastName"].ToString(), result["gender"].ToString(), ConstantLiterals.PARENT);
                        objectListAdapters.Add(obAdb);
                    }
                }

                sqlCon.Close(); sqlCon.Open();
                query = "SELECT * FROM Classroom";
                cmd.CommandText = query;
                result.Close();
                result = cmd.ExecuteReader();

                if (result.HasRows)
                {
                    Classroom temp;
                    while (result.Read())
                    {
                        temp = new Classroom(int.Parse(result["classroomID"].ToString()), result["sectionName"].ToString()[0], int.Parse(result["gradelevel"].ToString()));
                        classrooms.Add(temp);
                    }
                }

                sqlCon.Close();
                result.Close();
                return (objectListAdapters, classrooms, noFemaleStaff, noMaleStaff);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return (null, null, 0, 0);
        }

        // 
        // Summary:
        //     Retrieve specific classrooms for a given grade-level
        //
        // Parameters:
        //   gradelevel:
        //     A value that represent a grade-level.
        public List<Classroom> GetSpecificGradeClassrooms(int gradelevel)
        {
            List<Classroom> classrooms = new List<Classroom>();
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT * FROM Classroom WHERE gradelevel = @tGradelevel";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tGradelevel", gradelevel);
                sqlCmd.Connection = sqlCon;

                var result = sqlCmd.ExecuteReader();
                if (result.HasRows)
                {
                    while (result.Read())
                    {
                        Classroom temp = new Classroom(int.Parse(result["classroomID"].ToString()), result["sectionName"].ToString()[0], int.Parse(result["gradelevel"].ToString()));
                        classrooms.Add(temp);
                    }
                }
                sqlCon.Close();
                return classrooms;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }
            return classrooms;
        }

        // 
        // Summary:
        //     Retrieve all available classrooms.
        public List<Classroom> GetAllClassrooms()
        {
            List<Classroom> classrooms = new List<Classroom>();
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT * FROM Classroom";
                sqlCmd.CommandText = query;
                sqlCmd.Connection = sqlCon;

                var result = sqlCmd.ExecuteReader();
                if (result.HasRows)
                {
                    while (result.Read())
                    {
                        Classroom temp = new Classroom(int.Parse(result["classroomID"].ToString()), result["sectionName"].ToString()[0], int.Parse(result["gradelevel"].ToString()));
                        classrooms.Add(temp);
                    }
                }
                sqlCon.Close();
                return classrooms;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }
            return classrooms;
        }

        // 
        // Summary:
        //     Insert student information in the database.
        //
        // Parameters:
        //   student:
        //     A Student class type object to accept a student informtaion in module.
        //   classroom:
        //     A classroom value if a student assigned a class at registration.
        public bool RegisterStudent(Student student, string? classroom)
        {
            bool status = false;
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                Guid studentID = Guid.NewGuid();
                string query = "INSERT INTO Student" +
                    "(studentID,firstName,middleName,lastName,gender,address_,phoneNumber,date_of_birth,date_of_join) " +
                    "VALUES(@tID,@tfName,@tmName,@tlName,@tGender,@tAddress,@tpNum,@tDB,@tDJ);";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tID", studentID.ToString());
                sqlCmd.Parameters.AddWithValue("@tfName", student.FirstName);
                sqlCmd.Parameters.AddWithValue("@tmName", student.MiddleName);
                sqlCmd.Parameters.AddWithValue("@tlName", student.LastName);
                sqlCmd.Parameters.AddWithValue("@tGender", student.Gender);
                sqlCmd.Parameters.AddWithValue("@tAddress", student.Address);
                sqlCmd.Parameters.AddWithValue("@tpNum", student.PhoneNo);
                sqlCmd.Parameters.AddWithValue("@tDB", student.DateOfBirth);
                sqlCmd.Parameters.AddWithValue("@tDJ", student.DateOfJoin);
                sqlCmd.Connection = sqlCon;

                var affectedRows = sqlCmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    sqlCon.Close();
                    Guid AccountID = account.CreateAccount(ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, sqlCon, student.DateOfJoin);

                    if (AccountID != Guid.Empty)
                    {
                        sqlCon.Open();
                        Guid parentID = Guid.NewGuid();
                        query = "INSERT INTO StudentParent" +
                            "(ParentID,firstName,middleName,lastName,gender,Address_,phoneNumber,Email) " +
                            "VALUES(@tPID,@tPfName,@tPmName,@tPlName,@tPGender,@tPAddress,@tPpNum,@tPEmail);";

                        sqlCmd.CommandText = query;
                        sqlCmd.Parameters.AddWithValue("@tPID", parentID.ToString());
                        sqlCmd.Parameters.AddWithValue("@tPfName", student.Parent.FirstName);
                        sqlCmd.Parameters.AddWithValue("@tPmName", student.Parent.MiddleName);
                        sqlCmd.Parameters.AddWithValue("@tPlName", student.Parent.LastName);
                        sqlCmd.Parameters.AddWithValue("@tPGender", student.Parent.Gender);
                        sqlCmd.Parameters.AddWithValue("@tPAddress", student.Parent.Address);
                        sqlCmd.Parameters.AddWithValue("@tPpNum", student.Parent.PhoneNo);
                        sqlCmd.Parameters.AddWithValue("@tPEmail", student.Parent.Email);

                        affectedRows = sqlCmd.ExecuteNonQuery();
                        if (affectedRows > 0)
                        {
                            sqlCon.Close(); sqlCon.Open();
                            query = "UPDATE Student SET accountID = @tAccountID, parentID = @tParentID" +
                                " WHERE studentID = @tStudentID";

                            sqlCmd.CommandText = query;
                            sqlCmd.Parameters.AddWithValue("@tAccountID", AccountID);
                            sqlCmd.Parameters.AddWithValue("@tParentID", parentID);
                            sqlCmd.Parameters.AddWithValue("@tStudentID", studentID);
                            affectedRows = sqlCmd.ExecuteNonQuery();

                            if (affectedRows > 0)
                            {
                                if (classroom != string.Empty)
                                {
                                    if (AssignClasrromForStudent(studentID, classroom))
                                    {
                                        status = true;
                                    }
                                }
                                else { status = true; }
                            }
                        }
                    }
                }
                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return status;
        }

        //
        // Summary:
        //     Insert employee information in the database.
        //
        // Parameters:
        //   basicinfo:
        //     A BasicInfo class type object to accept a employee informtaion in module.
        public bool RegisterEmployee(BasicInfo basicInfo)
        {
            Guid guid = Guid.NewGuid();
            basicInfo.ID = guid;
            bool successFlag = false;
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCommand = new SqlCommand();
                string query = "INSERT INTO Employee" +
                    "(employeeID,firstName,middleName,lastName,gender,address_,phoneNumber,email,role_,date_of_birth,date_of_join)" +
                    " VALUES(@tID,@tfName,@tmName,@tlName,@tGender,@tAddress,@tpNum,@tEmail,@tRole,@tDB,@tDJ)";
                sqlCommand.CommandText = query;
                sqlCommand.Parameters.AddWithValue("@tID", guid.ToString());
                sqlCommand.Parameters.AddWithValue("@tfName", basicInfo.FirstName);
                sqlCommand.Parameters.AddWithValue("@tmName", basicInfo.MiddleName);
                sqlCommand.Parameters.AddWithValue("@tlName", basicInfo.LastName);
                sqlCommand.Parameters.AddWithValue("@tGender", basicInfo.Gender);
                sqlCommand.Parameters.AddWithValue("@tAddress", basicInfo.Address);
                sqlCommand.Parameters.AddWithValue("@tpNum", basicInfo.PhoneNo);
                sqlCommand.Parameters.AddWithValue("@tEmail", basicInfo.Email);
                sqlCommand.Parameters.AddWithValue("@tRole", basicInfo.Role);
                sqlCommand.Parameters.AddWithValue("@tDB", basicInfo.DateOfBirth);
                sqlCommand.Parameters.AddWithValue("@tDJ", basicInfo.DateOfJoin);
                sqlCommand.Connection = sqlCon;

                var affectedRows = sqlCommand.ExecuteNonQuery();
                if (affectedRows == 1)
                {
                    sqlCon.Close();
                    Guid AccountGuid = account.CreateAccount(basicInfo.Role, sqlCon, basicInfo.DateOfJoin);

                    if (AccountGuid != Guid.Empty)
                    {
                        sqlCon.Open();
                        query = "UPDATE Employee SET account_id = @tAccountID WHERE employeeID = @tEmployeeID";
                        sqlCommand.CommandText = query;
                        sqlCommand.Parameters.AddWithValue("@tAccountID", AccountGuid);
                        sqlCommand.Parameters.AddWithValue("@tEmployeeID", guid.ToString());
                        affectedRows = sqlCommand.ExecuteNonQuery();

                        if (affectedRows == 1) { successFlag = true; }
                    }
                }
                sqlCon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return successFlag;
        }

        //
        // Summary:
        //     Retrieve subjects that are available for a given grade level.
        //
        // Parameters:
        //   gradelevel:
        //     This value is represent a grade-level.
        public List<ClassSubject>? GetSubjects(int gradelevel)
        {
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                List<ClassSubject> classSubjects = new List<ClassSubject>();

                string query = "SELECT * FROM ClassSubject WHERE gradelevel = @tGradeLevel";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tGradeLevel", gradelevel);
                sqlCmd.Connection = sqlCon;

                var Rows = sqlCmd.ExecuteReader();
                if (Rows.HasRows)
                {
                    ClassSubject temp;
                    while (Rows.Read())
                    {
                        temp = new ClassSubject(int.Parse(Rows["classsubjectID"].ToString()), Rows["subjectName"].ToString(), Rows["description_"].ToString(), int.Parse(Rows["gradelevel"].ToString()));
                        classSubjects.Add(temp);
                    }
                }
                sqlCon.Close();
                return classSubjects;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }
            return null;
        }

        // 
        // Summary:
        //     Retrieve all available grade-levels.
        public List<Grade>? GetGradeLevels()
        {
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                List<Grade> gradeLevels = new List<Grade>();
                string query = "SELECT * FROM Grade";

                sqlCmd.CommandText = query;
                sqlCmd.Connection = sqlCon;
                var Rows = sqlCmd.ExecuteReader();

                if (Rows.HasRows)
                {
                    Grade grade;
                    while (Rows.Read())
                    {
                        grade = new Grade(int.Parse(Rows["gradelevel"].ToString()));
                        gradeLevels.Add(grade);
                    }
                }
                sqlCon.Close();
                return gradeLevels;
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }
            return null;
        }

        // 
        // Summary:
        //     Insert a grade level in to the database.
        public bool AddGradeLevel(int gradelevel)
        {
            bool insertStatus = false;
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "INSERT INTO Grade(gradelevel) VALUES(@tGradeLevel)";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tGradeLevel", gradelevel);
                sqlCmd.Connection = sqlCon;
                var affectedRows = sqlCmd.ExecuteNonQuery();

                if (affectedRows > 0) insertStatus = true;
                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }
            return insertStatus;
        }

        // 
        // Summary:
        //     Insert a subject in to the database.
        //
        // Parameters:
        //   gradelevel:
        //     Grade level that the subject to be insert is for. 
        //   subjectName:
        //     Subject name.
        //   subjectDescription:
        //     Subject description.
        public bool AddSubject(int gradelevel, string subjectName, string subjectDescription)
        {
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "INSERT INTO ClassSubject(subjectName, gradelevel, description_)" +
                    " Values(@tSubjectName, @tGradeLevel, @tDescription)";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tSubjectName", subjectName);
                sqlCmd.Parameters.AddWithValue("@tGradeLevel", gradelevel);
                sqlCmd.Parameters.AddWithValue("@tDescription", subjectDescription);
                sqlCmd.Connection = sqlCon;

                var affectedRows = sqlCmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    sqlCon.Close();
                    return true;
                }
                sqlCon.Close();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return false;
        }

        // 
        // Summary:
        //     Insert a classroom in to the database.
        //
        // Parameters:
        //   gradelevel:
        //     Grade level that the classroom to be insert is for. 
        //   section:
        //     Section name.
        public bool AddClassroom(int gradelevel, char section)
        {
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "INSERT INTO Classroom(sectionName, gradelevel) VALUES(@tSectionName, @tGradelevel)";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tSectionName", section);
                sqlCmd.Parameters.AddWithValue("@tGradelevel", gradelevel);
                sqlCmd.Connection = sqlCon;

                var affectedRows = sqlCmd.ExecuteNonQuery();
                if (affectedRows > 0) { sqlCon.Close(); return true; }
                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return false;
        }

        //
        // Summary:
        //     Validate if the teacher is already assigned.
        //
        // Parameters:
        //   sqlCon:
        //     To use the connection from it's invoker scope.
        //   teacherID:
        //     The teacher unique identifier.
        //   classroomId:
        //     The classroom to check that if it already assigned for the teacher.
        //   subjectID:
        //     The subject to check that if it already assigned for the teacher.
        public int IsTeacherAlreadyAssigned(SqlConnection sqlCon, Guid teacherID, int classroomId, int subjectID)
        {
            int opCode = -1;
            try
            {
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT *" +
                    " FROM TeachingClassroom" +
                    " WHERE classroomID = @tClassroomID" +
                    " AND employeeID = @tEmployeeID" +
                    " AND classsubjectID = @tClassSubjectID;";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tClassroomID", classroomId);
                sqlCmd.Parameters.AddWithValue("@tEmployeeID", teacherID.ToString());
                sqlCmd.Parameters.AddWithValue("@tClassSubjectID", subjectID);
                sqlCmd.Connection = sqlCon;

                var affectedRows = sqlCmd.ExecuteReader();
                if (affectedRows.HasRows) { opCode = 0; }
                else { opCode = 1; }

                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return opCode;
        }

        //
        // Summary:
        //     Assign a classroom and subject for teacher.
        //
        // Parameters:
        //   employeeID:
        //     The employee unique identifier.
        //   classroomName:
        //     The classroom to assign for the teacher.
        //   subjectName:
        //     The subject to assign for the teacher.
        public int AssignClassroomAndSubjectForTeacher(Guid employeeID, string classroomName, string subjectName)
        {
            int opCode = -1;
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                int gradeLevel = int.Parse(classroomName[0].ToString());

                int subjectID = GetSubjectID(gradeLevel, subjectName, sqlCon);
                sqlCon.Open();
                int classroomID = GetClassroomID(gradeLevel, classroomName[1], sqlCon);
                sqlCon.Open();

                if (subjectID != -1 && classroomID != -1)
                {
                    int isAlreadyAssigned = IsTeacherAlreadyAssigned(sqlCon, employeeID, classroomID, subjectID);
                    sqlCon.Open();

                    if (isAlreadyAssigned == 1)
                    {
                        string query = "INSERT INTO TeachingClassroom(classroomId,employeeID,classsubjectID) " +
                        "VALUES(@tClassroomID, @tEmployeeID, @tClassSubjectID);";
                        sqlCmd.CommandText = query;
                        sqlCmd.Parameters.AddWithValue("@tClassroomID", classroomID);
                        sqlCmd.Parameters.AddWithValue("@tEmployeeID", employeeID.ToString());
                        sqlCmd.Parameters.AddWithValue("@tClassSubjectID", subjectID);
                        sqlCmd.Connection = sqlCon;

                        var affecetdRows = sqlCmd.ExecuteNonQuery();
                        if (affecetdRows > 0) { opCode = 0; }
                    }
                    else { opCode = 1; }
                }

                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return opCode;
        }

        //
        // Summary:
        //     Validate if the student has a classroom.
        //
        // Parameters:
        //   studentID:
        //     The student unique identifier.
        //   sqlCon:
        //     To use the connection from it's invoker scope.
        public int IsStudentAlreadyAssignrd(Guid studentID, SqlConnection sqlCon)
        {
            int opCode = -1;

            try
            {
                SqlCommand sqlCmd = new SqlCommand();
                string query = "" +
                    "SELECT * " +
                    "FROM ClassroomStudent" +
                    " WHERE studentID = @tStudentID;";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tStudentID", studentID.ToString());
                sqlCmd.Connection = sqlCon;

                var affectedRow = sqlCmd.ExecuteReader();
                if (affectedRow.HasRows) { opCode = 0; }
                else { opCode = 1; }

                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return opCode;
        }

        // 
        // Summary:
        //     Assign a classroom for student.
        //
        // Parameters:
        //   studentID:
        //     The student unique identifier.
        //   classroom:
        //     Classroom value that the student is to be assigned.
        public bool AssignClasrromForStudent(Guid studentID, string classroom)
        {
            bool status = false;
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                int classroomID, grade = int.Parse(classroom[0].ToString());
                int isAlreadyAssigned = IsStudentAlreadyAssignrd(studentID, sqlCon);
                sqlCon.Open();

                if ((classroomID = GetClassroomID(grade, classroom[1], sqlCon)) != -1 && isAlreadyAssigned == 1)
                {
                    SqlCommand sqlCmd = new SqlCommand();
                    string query = "INSERT INTO ClassroomStudent(studentID, classroomID)" +
                        " VALUES(@tStudentID, @tClassroomID);";
                    sqlCmd.CommandText = query;
                    sqlCmd.Parameters.AddWithValue("@tStudentID", studentID.ToString());
                    sqlCmd.Parameters.AddWithValue("@tClassroomID", classroomID);
                    sqlCmd.Connection = sqlCon; sqlCon.Open();

                    var affectedRow = sqlCmd.ExecuteNonQuery();
                    if (affectedRow == 1) { status = true; }
                }
                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
                ;
            }

            return status;
        }

        // 
        // Summary:
        //     Assign a classroom for baby-sitter.
        //
        // Parameters:
        //   employeeID:
        //     The employee unique identifier.
        //   classroom:
        //     Classroom value that the baby-sitter is to be assigned.
        public int AssignClassroomForBabysitter(Guid employeeID, string classroom)
        {
            int opCode = -1;

            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                int grade = int.Parse(classroom[0].ToString());
                int classroomID = GetClassroomID(grade, classroom[1], sqlCon);
                sqlCon.Open();

                if (classroomID != -1)
                {
                    if (IsBabysitterAlreadyAssigned(sqlCon, employeeID, classroomID) == 1)
                    {
                        sqlCon.Open();
                        string query = "INSERT INTO BabysitterClassroom(employeeID, classroomID)" +
                            " VALUES(@tEmployeeID, @tClassroomID)";
                        sqlCmd.CommandText = query;
                        sqlCmd.Parameters.AddWithValue("@tEmployeeID", employeeID);
                        sqlCmd.Parameters.AddWithValue("@tClassroomID", classroomID);
                        sqlCmd.Connection = sqlCon;
                        var affectedRow = sqlCmd.ExecuteNonQuery();

                        if (affectedRow > 0) { opCode = 0; }
                        else { opCode = 2; }
                    }
                    else
                    {
                        opCode = 1;
                    }
                }
                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return opCode;
        }

        //
        // Summary:
        //     Validate if the baby-sitter is already assigned for the given classroom.
        //
        // Parameters:
        //   babysitterID:
        //     The baby-sitter unique identifier.
        //   sqlCon:
        //     To use the connection from it's invoker scope.
        //   classroomID:
        //     Classroom value that to check if the baby-sitter is already assigned for.
        public int IsBabysitterAlreadyAssigned(SqlConnection sqlCon, Guid babysitterId, int classroomID)
        {
            int opCode = -1;

            try
            {
                SqlCommand sqlCmd = new SqlCommand();
                string query = "" +
                    "SELECT * " +
                    "FROM BabysitterClassroom " +
                    "WHERE employeeID = @tEmployeeID " +
                    "AND classroomID = @tClassroomID";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tEmployeeID", babysitterId.ToString());
                sqlCmd.Parameters.AddWithValue("@tClassroomID", classroomID);
                sqlCmd.Connection = sqlCon;

                var affectedRow = sqlCmd.ExecuteReader();
                if (affectedRow.HasRows) { opCode = 0; }
                else { opCode = 1; }

                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return opCode;
        }

        //
        // Summary:
        //     Retrieve a specific classroom id using a given grade and section name.
        //
        // Parameters:
        //   grade:
        //     Grade level of the classroom.
        //   sectionName:
        //     Section name of the classroom.
        //   sqlCon:
        //     To use the connection from it's invoker scope.
        public int GetClassroomID(int grade, char sectionName, SqlConnection sqlCon)
        {
            int classroomId = -1;
            try
            {
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT * FROM Classroom WHERE sectionName = @tSectionName AND gradelevel = @tGradeLevel;";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tSectionName", sectionName);
                sqlCmd.Parameters.AddWithValue("@tGradeLevel", grade);
                sqlCmd.Connection = sqlCon;

                var Row = sqlCmd.ExecuteReader();
                if (Row.HasRows)
                {
                    if (Row.Read())
                    {
                        classroomId = int.Parse(Row["classroomID"].ToString());
                    }
                }
                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return classroomId;
        }

        //
        // Summary:
        //     Retrieve a specific subject id using a given grade level and subject name.
        //
        // Parameters:
        //   gradelevel:
        //     Grade level of the subject.
        //   SubjectName:
        //     Subject name of the subject.
        //   sqlCon:
        //     To use the connection from it's invoker scope.
        public int GetSubjectID(int gradeLevel, string subjectName, SqlConnection sqlCon)
        {
            int subjectID = -1;
            try
            {
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT * FROM ClassSubject WHERE SubjectName = @tSubjectName AND gradelevel = @tGradeLevel;";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tSubjectName", subjectName);
                sqlCmd.Parameters.AddWithValue("@tGradeLevel", gradeLevel);
                sqlCmd.Connection = sqlCon;

                var Row = sqlCmd.ExecuteReader();
                if (Row.HasRows)
                {
                    if (Row.Read())
                    {
                        subjectID = int.Parse(Row["classsubjectID"].ToString());
                    }
                }
                sqlCon.Close();
            }
            catch (SqlException Ex)
            {
                MessageBox.Show(Ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return subjectID;
        }

        //
        public List<Announcement>? GetAnnouncements() => new SharedBehaviours().GetAnnouncements();

        //
        public bool SetAnnouncements(Announcement announcement)
        {
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "INSERT INTO Announcement(subject_, body, post_date) " +
                    "VALUES(@sub, @body, @post_date)";

                sqlCmd.CommandText = query;
                sqlCmd.Connection = sqlCon;
                sqlCmd.Parameters.AddWithValue("@sub", announcement.Subject);
                sqlCmd.Parameters.AddWithValue("@body", announcement.Message);
                sqlCmd.Parameters.AddWithValue("@post_date", announcement.PostDate);

                int affectedRow = sqlCmd.ExecuteNonQuery();
                sqlCon.Close();
                if (affectedRow > 0) { return true; }
            }
            catch (SqlException Ex)
            {

            }

            return false;
        }
    }
}