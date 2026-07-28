using Npgsql;
using StudentPortal.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public static class GetEmailExist
    {
        public static bool IsEmailExists(string Email)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM SignUp_Student WHERE Email_Address= @email";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("email", Email);
                    long count = (long)cmd.ExecuteScalar();

                    return count > 0;
                }
            }
        }
    }
}
