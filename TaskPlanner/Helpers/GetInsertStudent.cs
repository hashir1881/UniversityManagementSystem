using Npgsql;
using StudentPortal.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public static class GetInsertStudent
    {
        public static int InsertStudent(string studentName, DateTime DOB, string Gender, string Phone_num, string department,string Email, string Program, string password)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "INSERT INTO Login_User (studentname, DOB, Gender, Phone_Number, EmailAddress, Program, Password) VALUES (@studentname, @DOB, @Gender, @Phone_Number, @Email_address, @Program, @password) RETURNING FormNumber";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("studentname", studentName);
                    cmd.Parameters.AddWithValue("DOB", DOB);
                    cmd.Parameters.AddWithValue("Gender", Gender);
                    cmd.Parameters.AddWithValue("Phone_Number", Phone_num);
                    cmd.Parameters.AddWithValue("Email_Address", Email);
                    cmd.Parameters.AddWithValue("Program", Program);
                    


                    var FormNumber = cmd.ExecuteScalar();
                    return Convert.ToInt32(FormNumber);
                }
            }
        }
    }
}
