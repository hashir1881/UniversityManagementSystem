using System;
using StudentPortal.Data;
using StudentPortal.Models;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace StudentPortal.Helpers
{
    public class GetProgram
    {
        public static List<Program_Model> GetAllProgram()
        {
            List<Program_Model> list = new List<Program_Model>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string Query = "SELECT p.program_id, p.program_name, p.department_id, d.department_name FROM programs p" +
                    " JOIN departments d ON p.department_id = d.department_id" +
                    " ORDER BY d.department_name, p.program_name";

                using (NpgsqlCommand cmd = new NpgsqlCommand(Query, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())

                {
                    while (reader.Read())
                    {
                        list.Add(new Program_Model
                        {
                            ProgramId = reader.GetInt32(0),
                            ProgramName = reader.GetString(1),
                            departmentId = reader.GetInt32(2),
                            DepartmentName = reader.GetString(3)
                        });
                    }
                }
            }
            return list;
        }


        public class GetUpdateProgram
        {
            public static void UpdateProgram(int program_id, string program_name, int department_id)
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = "UPDATE Programs SET Program_name = @program_name, department_id = @department_id WHERE program_id = @program_id";


                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))

                    {
                        cmd.Parameters.AddWithValue("program_name", program_name);
                        cmd.Parameters.AddWithValue("department_id", department_id);
                        cmd.Parameters.AddWithValue("program_id", program_id);
                        cmd.ExecuteNonQuery();

                    }

                }
            }
        }


        public class GetDeleteProgram
        {
            public static void DeleteProgram(int programid)
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = "DELETE FROM Programs WHERE Program_id = @programid";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("programid", programid);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }



        public class GetAddProgram
        {
            public static void AddProgram(string program_name, int depart_id)
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Programs(program_name, department_id) VALUES(@program_name, @depart_id)";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("program_name", program_name);
                        cmd.Parameters.AddWithValue("depart_id", depart_id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }



        public static List<Program_Model> SearchByProgram(string searchTerm)
        {
            List<Program_Model> list = new List<Program_Model>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT p.program_id, p.program_name, p.department_id, d.department_name
                                  FROM programs p
                                  JOIN departments d ON p.department_id = d.department_id
                                  WHERE p.program_name ILIKE @search
                                  ORDER BY d.department_name, p.program_name";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("search", "%" + searchTerm + "%");

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Program_Model
                            {
                                ProgramId = reader.GetInt32(0),
                                ProgramName = reader.GetString(1),
                                departmentId = reader.GetInt32(2),
                                DepartmentName = reader.GetString(3),
                            });
                        }
                    }
                    return list;
                } }



        }


        public static List<string> GetAllProgramNames()
        {
            List<string> list = new List<string>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT program_name FROM programs ORDER BY program_name";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(reader.GetString(0));
                    }
                }
            }
            return list;
        }

    }
}
