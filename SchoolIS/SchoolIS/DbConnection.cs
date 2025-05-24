using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS
{
    internal sealed class DbConnection
    {
        /* Constructors */
        public DbConnection()
        {
            ConnectionString = "Data Source=Nabet-Yeking\\SQLEXPRESS;Initial Catalog=School-MS;Integrated Security=True;Trust Server Certificate=True";
            sqlCon = new SqlConnection();
        }

        /* Methods */
        public SqlConnection OpenConnection()
        {
            try
            {
                sqlCon.ConnectionString = ConnectionString;
                sqlCon.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ConstantLiterals.DATABASE_CONNECTION_ERROR_TITTLE, MessageBoxButtons.OK);
            }

            return sqlCon;
        }

        /* Data Members */
        private readonly string ConnectionString;
        private SqlConnection sqlCon;
    }
}