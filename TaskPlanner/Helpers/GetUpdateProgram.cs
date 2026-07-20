using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public class GetUpdateProgram
    {
        public static void UpdateProgram(int program_id, string program_name, int depart_id)
        {
            using(NpgsqlConnection conn = new NpgsqlConnection())
            {
                conn.Open();

                string query = "UPDATE Programs SET Program_name = @program_name, department_id = @depart_id WHERE program_id = @program_id";


                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                
                {
                    cmd.Parameters.AddWithValue("program_name", program_name);
                    cmd.Parameters.AddWithValue("department_id", depart_id);
                    cmd.Parameters.AddWithValue("program_id", program_id);
                    cmd.ExecuteNonQuery();
                 
                }

                }
            }
        }
    }
