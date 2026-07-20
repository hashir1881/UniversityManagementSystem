using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public class GetUpdateDepart
    {
        public static void UpdateDepart(string Departnew_name, int Depart_Id)
        {
            using(NpgsqlConnection conn = new NpgsqlConnection())
            {
                conn.Open();
                string query = "UPDATE Departments SET Department_name = @Depart_name WHERE department_id = @Depart_id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn)) 
                {
                    cmd.Parameters.AddWithValue("Depart_name", Departnew_name);
                    cmd.Parameters.AddWithValue("Depart_Id", Depart_Id);
                    cmd.ExecuteNonQuery();

                }
            }
        }
    }
}
