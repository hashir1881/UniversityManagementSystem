using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public class GetDeleteProgram
    {
        public static void DeleteProgram(int programid)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection())
            {
                conn.Open();

                string query = "DELETE FROM Programs WHERE Program_id = @programid";

                using(NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("programid", programid);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
