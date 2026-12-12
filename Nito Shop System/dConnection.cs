using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nito_Shop_System
{
    public static class dConnection
    {
        public static string ConnectionString = ReadConnectionString();

        private static string ReadConnectionString()
        {
            string path = Application.StartupPath + "\\config.txt";

            if (!File.Exists(path))
            {
                MessageBox.Show("config.txt was not found. Please put it in the same folder as the program.");
                Environment.Exit(0);
            }

            using (StreamReader reader = new StreamReader(path))
            {
                return reader.ReadToEnd().Trim();
            }
        }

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
