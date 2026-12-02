using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nito_Shop_System
{
    public static class dConnection
    {
        public static string ConnectionString = @"Data Source=LAPTOP-JBA0TGBN\SQLEXPRESS;Initial Catalog=Nito_DB;Integrated Security=True;TrustServerCertificate=True";

        public static DataTable GetData(string query)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int Execute(string query)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

    }
}
