using System;
using StudentPortal.Data;
using StudentPortal.Models;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace StudentPortal.Helpers
{
    public class GetProgramList
    {
        public static List<Program_Model> GetAllProgram()
        {
            List<Program_Model> list = new List<Program_Model>();

            using(NpgsqlConnection conn = new NpgsqlConnection())
            {
                conn.Open();

                string Query = "SELECT Program_id, Program_name FROM Programs ORDER BY program_name";

                using(NpgsqlCommand cmd = new NpgsqlCommand(Query, conn))
                using(NpgsqlDataReader reader = cmd.ExecuteReader())

                {
                    while (reader.Read())
                    {
                        list.Add(new Program_Model{
                            ProgramId = reader.GetInt32(0),
                            ProgramName = reader.GetString(1),
                            departmentId = reader.GetInt32(2)
                        });
                    }
                }
            }
            return list;
        }
    }
}
