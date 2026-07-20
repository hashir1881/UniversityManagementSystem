using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public class GetDeleteDepatment
    {
        public static void DeleteDepart(int Depart_id)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection())
            {
                conn.Open();
                string query = "DELETE FROM departments WHERE department_id = @Depart_id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("Depart_Id", Depart_id);
                    cmd.ExecuteNonQuery();

                }
            }
        }
    }
}
    

