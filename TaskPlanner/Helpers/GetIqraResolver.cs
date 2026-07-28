using Npgsql;
using StudentPortal.Data;
using StudentPortal.Models;
using StudentPortal.Resolvers;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public class GetIqraResolver : IUniversityResolver
    {
        public ExternalStudentModel FetchStudentData(string studentName, string Email)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT std_name, sex, bith_date, contact_no, mail, Dept, CGPA, Program FROM IqraUniversity WHERE std_name = @name AND mail = @email";

                using(NpgsqlCommand cmd = new NpgsqlCommand(query, conn))

                {
                    cmd.Parameters.AddWithValue("name", studentName);
                    cmd.Parameters.AddWithValue("email", Email);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        

                        if (reader.Read())
                        {
                            return new ExternalStudentModel
                            {
                                StudentName = reader.GetString(reader.GetOrdinal("std_name")),
                                Gender = reader.GetString(reader.GetOrdinal("sex")),
                                DateOfBirth = reader.GetDateTime(reader.GetOrdinal("bith_date")),
                                PhoneNumber = reader.GetString(reader.GetOrdinal("contact_no")),
                                Email = reader.GetString(reader.GetOrdinal("mail")),
                                Department = reader.GetString(reader.GetOrdinal("dept")),
                                Programs = reader.GetString(reader.GetOrdinal("Program")),
                                CGPA = reader.GetDecimal(reader.GetOrdinal("CGPA"))

                            };
                        }
                        return null;
                    }

                }
            }
        }
    }
}
