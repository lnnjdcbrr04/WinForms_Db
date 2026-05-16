using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace WinForms_Db
{
    public class UserController
    {

        string connString = @"Data Source=ANNEX-PC00;Initial Catalog=WinForms;User ID=cabrera.399812;Password=123456;TrustServerCertificate=True";

        public DataTable LoadData()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connString))
            {

                conn.Open();
                string query = "Select * from UserTable";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }

                conn.Close();
            }

            return dt;
        }

        public void AddUser(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {

                conn.Open();

                string query = "INSERT INTO UserTable(username, password) VALUES (@username, @password)";
                using (SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("username", username);
                    cmd.Parameters.AddWithValue("password", password);
                    cmd.ExecuteNonQuery();
                }
                
                conn.Close();
            }
        }

    }
}
