using Npgsql;
using StudentPortal.Data;
using StudentPortal.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace StudentPortal.Helpers
{
    public class GetProgramsByDepartment
    {
        public static List<Program_Model> ProgramsByDepartment(int departmentId)
        {
            List<Program_Model> list = new List<Program_Model>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT program_id, program_name, department_id FROM programs WHERE department_id = @deptId ORDER BY program_name";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("deptId", departmentId);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) {

                            list.Add(new Program_Model
                            {
                                ProgramId = reader.GetInt32(0),
                                ProgramName = reader.GetString(1),
                                departmentId = reader.GetInt32(2)
                            });



                    }
                    }

                }

            }
            return list;
        }
    } }
