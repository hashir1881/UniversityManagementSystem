using Npgsql;
using StudentPortal.Models;
using StudentPortal.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public static class GetDepartment
    {
        public static List<Department_Model> GetAllDepartments()
        {
            List<Department_Model> list = new List<Department_Model>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT department_id, department_name FROM departments ORDER BY department_name";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Department_Model
                        {
                            DepartmentId = reader.GetInt32(0),
                            DepartmentName = reader.GetString(1)
                        });
                    }
                }

                return list;
            }
        }

    
            public static void DeleteDepart(int Depart_id)
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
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
        


    
       
            public static void AddDepartment(string depart_name)
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = "INSERT INTO Departments (Department_Name) VALUES (@depart_name)";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("depart_name", depart_name);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        



     
        
            public static void UpdateDepart(string Departnew_name, int Depart_Id)
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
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


        public static List<Program_Model> SearchByDeaprtment(string SearchTerm)
        {
            List<Program_Model> list = new List<Program_Model>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT p.program_id, p.program_name, p.department_id, d.department_name 
                                FROM programs p JOIN departments d ON p.department_id = d.department_id 
                                WHERE d.department_name ILIKE @search 
                                ORDER BY d.department_name, p.program_name";

                using(NpgsqlCommand cmd = new NpgsqlCommand( query, conn))
                {
                    cmd.Parameters.AddWithValue("search", "%" + SearchTerm + "%");

                    using (NpgsqlDataReader reader = cmd.ExecuteReader()) 
                    {
                        while (reader.Read()){
                            list.Add(new Program_Model
                            {
                                ProgramId = reader.GetInt32(0),
                                ProgramName = reader.GetString(1),
                                departmentId = reader.GetInt32(2),
                                DepartmentName = reader.GetString(3),
                                
                            });
                        }
                        {
                            
                        }
                    }
                }
            }
            return list;
        }


        public static List<string> GetAllDepartmentNames()
        {
            List<string> list = new List<string>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT department_name FROM departments ORDER BY department_name";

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
