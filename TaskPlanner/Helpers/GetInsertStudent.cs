using Npgsql;
using StudentPortal.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public static class GetInsertStudent
    {
        public static int InsertStudent(string studentName, DateTime DOB, string Gender, string Phone_num, int selectedDeptId, int SelectedProgramID,string Email, string password)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "INSERT INTO SignUp_Student (studentname, DOB, Gender, Phone_Number, Email_Address, program_id,department_id, Password) VALUES (@studentname, @DOB, @Gender, @Phone_Number, @Email_address, @ProgramID,@DepartID ,@password) RETURNING FormNumber";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("studentname", studentName);
                    cmd.Parameters.AddWithValue("DOB", DOB);
                    cmd.Parameters.AddWithValue("Gender", Gender);
                    cmd.Parameters.AddWithValue("ProgramID", SelectedProgramID);
                    cmd.Parameters.AddWithValue("DepartID", selectedDeptId);
                    cmd.Parameters.AddWithValue("Phone_Number", Phone_num);
                    cmd.Parameters.AddWithValue("Email_Address", Email);
                    cmd.Parameters.AddWithValue("Password", password);
                    


                    var FormNumber = cmd.ExecuteScalar();
                    return Convert.ToInt32(FormNumber);
                }
            }
        }
    }
}
