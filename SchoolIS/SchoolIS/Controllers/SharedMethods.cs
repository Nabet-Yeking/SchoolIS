using Microsoft.Data.SqlClient;
using SchoolIS.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.Controllers
{
    internal sealed class SharedBehaviours
    {
        //
        // Summary:
        public List<Announcement>? GetAnnouncements()
        {
            List<Announcement>? announcements = null;
            try
            {
                SqlConnection sqlCon = new DbConnection().OpenConnection();
                SqlCommand sqlCmd = new SqlCommand();
                string query = "SELECT * FROM Announcement";
                sqlCmd.CommandText = query;
                sqlCmd.Connection = sqlCon;

                var response = sqlCmd.ExecuteReader();
                if (response.HasRows)
                {
                    announcements = new List<Announcement>();
                    while (response.Read())
                    {
                        Announcement temp = new Announcement();
                        temp.PostDate = response["post_date"].ToString();
                        temp.Subject = response["subject_"].ToString();
                        temp.Message = response["body"].ToString();
                        announcements.Add(temp);
                    }
                }

                sqlCon.Close();
            }
            catch (SqlException Ex)
            {

            }

            return announcements;
        }
    }
}
