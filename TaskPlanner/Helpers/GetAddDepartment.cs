using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public class GetAddDepartment
    {
        public static void AddDepartment(string depart_name)
        {
            using(NpgsqlConnection conn = new NpgsqlConnection())
            {
                conn.Open();

                string query = "INSERT INTO (Departments) VALUES (@depart_name)";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("name", depart_name);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
