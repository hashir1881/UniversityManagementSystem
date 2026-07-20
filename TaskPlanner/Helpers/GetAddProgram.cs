using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public class GetAddProgram
    {
        public static void AddProgram(string program_name , int depart_id)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection())
            {
                conn.Open();
                string query = "INSERT INTO Programs(program_name, department_id) VALUES(@program_name, @depart_id)";

                using(NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("program_name", program_name);
                    cmd.Parameters.AddWithValue("depart_id", depart_id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
