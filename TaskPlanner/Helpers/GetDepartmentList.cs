using Npgsql;
using StudentPortal.Models;
using StudentPortal.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public static class GetDepartmentList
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
    }
}
