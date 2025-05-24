using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SchoolIS.DTOs;

namespace SchoolIS.Controllers
{
    internal sealed class Account
    {
        /* Data Members Of Account */
        public Guid AccountID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        /* Constructors */
        public Account()
        {
            AccountID = Guid.Empty;
            UserName = "";
            Password = "";
            Role = "";
        }

        /* Methods */
        //
        // Summary:
        //     Form a unique username for newly created account by using a username sequence number from the database.
        //
        // Exceptions:
        //   SqlException:
        //     A Connection error.
        public (BasicInfo, bool) ValidateAccount(string username, string password)
        {
            BasicInfo basicInfo = new BasicInfo();

            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                if (sqlCon != null)
                {
                    SqlCommand sqlcmd = new SqlCommand();
                    string query = "SELECT * FROM Account WHERE username = @tUsername AND password_ = @tPassword";

                    sqlcmd.CommandText = query;
                    sqlcmd.Parameters.AddWithValue("@tUsername", username);
                    sqlcmd.Parameters.AddWithValue("@tPassword", password);
                    sqlcmd.Connection = sqlCon;

                    var response = sqlcmd.ExecuteReader();
                    if (response.HasRows)
                    {
                        if (response.Read())
                        {
                            Role = response["role_"].ToString();
                            AccountID = Guid.Parse(response["account_id"].ToString());
                            UserName = response["username"].ToString();
                            Password = password;

                            sqlCon.Close(); sqlCon.Open();
                            if (Role == ConstantLiterals.STUDENT)
                            {
                                query = "SELECT * FROM Student WHERE accountID = @tAccountID";
                                sqlcmd.CommandText = query;
                                string accountID = AccountID.ToString();
                                sqlcmd.Parameters.AddWithValue("@tAccountID", accountID);

                                response.Close();
                                response = sqlcmd.ExecuteReader();
                                if (response.HasRows)
                                {
                                    if (response.Read())
                                    {
                                        basicInfo.ID = Guid.Parse(response["studentID"].ToString());
                                        basicInfo.FirstName = response["firstName"].ToString();
                                        basicInfo.MiddleName = response["middleName"].ToString();
                                        basicInfo.LastName = response["lastName"].ToString();
                                        basicInfo.Gender = response["gender"].ToString();
                                        basicInfo.DateOfBirth = response["date_of_birth"].ToString();
                                        basicInfo.Role = Role;
                                        sqlCon.Close();
                                        return (basicInfo, true);
                                    }
                                }
                            }
                            else
                            {
                                query = "SELECT * FROM Employee WHERE account_id = @tAccountID";
                                sqlcmd.CommandText = query;
                                string accountID = AccountID.ToString();
                                sqlcmd.Parameters.AddWithValue("@tAccountID", accountID);

                                response.Close();
                                response = sqlcmd.ExecuteReader();
                                if (response.HasRows)
                                {
                                    if (response.Read())
                                    {
                                        basicInfo.ID = Guid.Parse(response["employeeID"].ToString());
                                        basicInfo.FirstName = response["firstName"].ToString();
                                        basicInfo.MiddleName = response["middleName"].ToString();
                                        basicInfo.LastName = response["lastName"].ToString();
                                        basicInfo.Gender = response["gender"].ToString();
                                        basicInfo.DateOfBirth = response["date_of_birth"].ToString();
                                        basicInfo.Role = Role;
                                        sqlCon.Close();
                                        return (basicInfo, true);
                                    }
                                }
                            }
                        }
                    }
                    sqlCon.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK);
            }

            return (basicInfo, false);
        }

        //
        // Summary:
        //     Form a unique username for newly created account by using a username sequence number from the database.
        //
        // Exceptions:
        //   SqlException:
        //     A Connection error.
        public int GetUniqueUserNameSequence()
        {
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT * FROM UniqueIDSequence WHERE UniqueIDFor = 'Username'";
                sqlCmd.CommandText = query;
                sqlCmd.Connection = sqlCon;

                var Rows = sqlCmd.ExecuteReader();
                if (Rows.HasRows)
                {
                    if (Rows.Read())
                    {
                        int id = int.Parse(Rows["id"].ToString());
                        sqlCon.Close();
                        return id;
                    }
                }

                sqlCon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK);
            }

            return -1;
        }

        //
        // Summary:
        //     Update a username sequence after username is formed by the previous sequence.
        //
        // Parameters:
        //   id:
        //     The previous username sequence.
        public void SetUniqueUserNameSequence(int id)
        {
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "UPDATE [UniqueIDSequence] SET id = @tNID WHERE UniqueIDFor = 'Username'";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tNID", id);
                sqlCmd.Connection = sqlCon;

                var affectedRows = sqlCmd.ExecuteNonQuery();
                if (affectedRows == 0)
                {
                    MessageBox.Show("Updating was not successful!", "Database Error", MessageBoxButtons.OK);
                }
                sqlCon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK);
            }
        }

        //
        // Summary:
        //    Create account.
        //
        // Parameters:
        //   role:
        //     This is a user role value who is account created for. 
        //   sqlCon:
        //     To use the connection from it's invoker scope.
        //   dateofjoin:
        //     This value is to form a username.
        public Guid CreateAccount(string role, SqlConnection sqlCon, string dateofjoin)
        {
            try
            {
                sqlCon.Open();
                Guid guid = Guid.NewGuid();
                int UniqueUsernameID = GetUniqueUserNameSequence();
                if (UniqueUsernameID == -1) { return Guid.Empty; }
                string UniqueUsername = $"Ms/{++UniqueUsernameID}/{DateTime.Parse(dateofjoin).Year}";

                SqlCommand sqlCmd = new SqlCommand();
                string query = "INSERT INTO Account(account_id,username,password_,role_) " +
                    "VALUES(@tAccountID,@tUsername,@tPwd,@tRole);";

                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tAccountID", guid.ToString());
                sqlCmd.Parameters.AddWithValue("@tUsername", UniqueUsername);
                sqlCmd.Parameters.AddWithValue("@tPwd", "123456");
                sqlCmd.Parameters.AddWithValue("@tRole", role);
                sqlCmd.Connection = sqlCon;

                var affectedRows = sqlCmd.ExecuteNonQuery();
                if (affectedRows != 0)
                {
                    SetUniqueUserNameSequence(UniqueUsernameID);
                }

                sqlCon.Close();
                if (affectedRows == 1) { return guid; }
                else return Guid.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK);
            }

            return Guid.Empty;
        }

        //
        // Summary:
        //     Update a user account password in database.
        //
        // Parameters:
        //   newPwd:
        //     A value to change the previous password by it.
        public bool ChangePassword(string newPwd)
        {
            bool opCode = false;
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();

                string query = "UPDATE Account SET password_ = @tNewPassword WHERE account_id = @tAccountID";
                sqlCmd.CommandText = query;
                sqlCmd.Parameters.AddWithValue("@tAccountID", AccountID);
                sqlCmd.Parameters.AddWithValue("@tNewPassword", newPwd);
                sqlCmd.Connection = sqlCon;
                var affectedRow = sqlCmd.ExecuteNonQuery();

                if (affectedRow > 0)
                {
                    Password = newPwd;
                    if (File.Exists(ConstantLiterals.COOKIE_FILE_NAME)) { File.Delete(ConstantLiterals.COOKIE_FILE_NAME); }
                    opCode = true;
                }

                sqlCon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK);
            }

            return opCode;
        }

        /* Destructor */
        public void DestructAccountMembers()
        {
            AccountID = Guid.Empty;
            UserName = "";
            Password = "";
            Role = "";
        }
    }
}