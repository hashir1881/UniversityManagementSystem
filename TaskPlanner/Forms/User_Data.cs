using Npgsql;
using Npgsql.Internal;
using StudentPortal.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace StudentPortal.Forms
{
    public partial class User_Data : Form
    {
        public User_Data()
        {
            InitializeComponent();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            LoadNextStudentId();
        }

        private void LoadNextStudentId()
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = "";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        var NextID = cmd.ExecuteScalar();
                        IdTextbox.Text = NextID.ToString();
                    }

                }

            }

            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Id : ", ex.Message);
            }
        }

        private bool IsEmailExists(string Email)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Login_User WHERE EmailAddress= @email";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("email", Email);
                    long count = (long)cmd.ExecuteScalar(); // Sirf ek value (COUNT) wapas leta hai

                    return count > 0; // true = already exists
                }
            }
        }

        private void DateTime_()
        {
            DateTime DOB = dateTimePicker1.Value.Date;

            if (DOB >= DateTime.Today)
            {
                MessageBox.Show("Invalid Date of Birth. You cannot be born in the future!", "Validation Error");
                return; 
            }

            int age = DateTime.Today.Year - DOB.Year;
            if (DOB.Date > DateTime.Today.AddYears(-age)) age--; 

            if (age < 18)
            {
                MessageBox.Show("You must be at least 18 years old to register.", "Validation Error");
                return;
            }

        }


        private void ClearFields()
        {
            NameTextbox.Clear();
            PhoneTextbox.Clear();
            EmailTextbox.Clear();
            GenderTextbox.SelectedIndex = -1;
            DepartTExtbox.SelectedIndex = -1;
            ProgramTextbox.SelectedIndex = -1;
            SemesterTextbox.SelectedIndex = -1;
            PassTextbox.Clear();
        }

        private void SubmitBtn_Click(object sender, EventArgs e)
        {
            string studentName = label.Text;
            DateTime DOB = dateTimePicker1.Value.Date;
            DateTime_();
            string Gender = GenderTextbox.Text;
            string Phone_num = PhoneTextbox.Text;
            string Email = EmailTextbox.Text;
            string depart = DepartTExtbox.Text;
            string Program = ProgramTextbox.Text;
            string Semester = SemesterTextbox.Text;
            string password = PassTextbox.Text;



            if (string.IsNullOrEmpty(studentName) && string.IsNullOrEmpty(Phone_num) && string.IsNullOrEmpty(Email) && string.IsNullOrEmpty(depart) && string.IsNullOrEmpty(Program) && string.IsNullOrEmpty(Semester) && string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please Fill All the Fields");
                return;
            }
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = "INSERT INTO Login_User (studentname, DOB, Gender, Phone_Number, EmailAddress, Department, Program, Semester, Password) VALUES (@name, @DOB, @Gender, @Phone, @Email, @Depart, @Program, @Semester, @pass) RETURNING RollNumber";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn)) 
                    {
                        cmd.Parameters.AddWithValue("studentname", studentName);
                        cmd.Parameters.AddWithValue("DOB", DOB);
                        cmd.Parameters.AddWithValue("Gender", Gender);
                        cmd.Parameters.AddWithValue("Phone_Number", Phone_num);
                        cmd.Parameters.AddWithValue("EmailAddress",Email);
                        cmd.Parameters.AddWithValue("department", depart);
                        cmd.Parameters.AddWithValue("Program",Program);
                        cmd.Parameters.AddWithValue("Semester", Semester);
                        cmd.Parameters.AddWithValue("Password",password);


                        var rollnum = cmd.ExecuteScalar();
                        MessageBox.Show($"Sign Up Successful! Your Roll Number is: {rollnum}");

                        ClearFields();
                        LoadNextStudentId();
                    }
                }
            }
            catch (PostgresException pgEx) 
            {
                MessageBox.Show("This Email Address has already been assigned to another student!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void EmailTextbox_Leave(object sender, EventArgs e)
        {
            string Email = EmailTextbox.Text;
            if (string.IsNullOrEmpty(Email)) return;

            if (IsEmailExists(Email))
            {
                MessageBox.Show("Email Already Registered");
                EmailTextbox.Focus();
            }

        }

        string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
        private void EmailTextbox_TextChanged(object sender, EventArgs e)
        {
            if (Regex.IsMatch(EmailTextbox.Text, pattern) == false)
            {
                EmailTextbox.Focus();
                errorProvider1.SetError(EmailTextbox, "Email should be in Right format");
            }
            else
            {
                errorProvider1.Clear();
            }
        }
    }
}
