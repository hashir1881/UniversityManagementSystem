using Npgsql;
using StudentPortal.Data;
using StudentPortal.Models;
using StudentPortal.Resolvers;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text;


namespace StudentPortal.Helpers
{
    public class SirsyedResolver : IUniversityResolver
    {
       public ExternalStudentModel FetchStudentData(string studentName, string Email)
        {
            using(NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT full_name, gender_type, dob, mobile, email_address,marks,depts,Programs FROM SirSyedUniversity WHERE full_name = @name AND email_address = @email";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("name", studentName);
                    cmd.Parameters.AddWithValue("email", Email);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader()) 
                    {
                        while (reader.Read())
                        {
                            return new ExternalStudentModel
                            {
                                StudentName = reader.GetString(reader.GetOrdinal("full_name")),
                                Gender = reader.GetString(reader.GetOrdinal("gender_type")),
                                DateOfBirth = reader.GetDateTime(reader.GetOrdinal("dob")),
                                PhoneNumber = reader.GetString(reader.GetOrdinal("mobile")),
                                Email = reader.GetString(reader.GetOrdinal("mail_address")),
                                Department = reader.GetString(reader.GetOrdinal("depts")),
                                Programs = reader.GetString(reader.GetOrdinal("Programs"))
                            };
                        }
                    }
                }
            }

            return null; 
                
        }
    }
}
