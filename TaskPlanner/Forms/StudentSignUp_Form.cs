using Npgsql;
using Npgsql.Internal;
using StudentPortal.Data;
using StudentPortal.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace StudentPortal.Forms
{
    public partial class StudentSignUp_Form : Form
    {
        public StudentSignUp_Form()
        {
            InitializeComponent();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            //IdTextbox.Text = "Auto-Generated";
            //IdTextbox.ReadOnly = true;
        }


        private void ClearFields()
        {
            NameTextbox.Clear();
            PhoneTextbox.Clear();
            EmailTextbox.Clear();
            GenderTextbox.SelectedIndex = -1;
            ProgramTextbox.SelectedIndex = -1;
            DepartTextbox.SelectedIndex = -1;
            PassTextbox.Clear();
            dateTimePicker1.Value = DateTime.Today;
            ConfirmTextbox.Clear();
        }

        private void SubmitBtn_Click(object sender, EventArgs e)
        {
            string studentName = NameTextbox.Text;
            DateTime DOB = dateTimePicker1.Value.Date;
            string Gender = GenderTextbox.Text;
            string Phone_num = PhoneTextbox.Text;
            string Email = EmailTextbox.Text;
            string Program = ProgramTextbox.Text;
            string Department = DepartTextbox.Text;
            string password = PassTextbox.Text;


            if (string.IsNullOrEmpty(studentName) ||
                string.IsNullOrEmpty(Phone_num) ||
                string.IsNullOrEmpty(Email) ||
                string.IsNullOrEmpty(Program) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please Fill All the Fields");
                return;
            }

            if (!GetValidDOB.IsDOBValid(dateTimePicker1.Value.Date))
            {
                return;
            }
            try
            {
                int FormNumber = GetInsertStudent.InsertStudent(studentName, DOB, Gender, Phone_num,
                                                       Email, Program, password);

                MessageBox.Show($"Sign Up Successful! Your Roll Number is: {FormNumber}", "Assigned RollNumber", MessageBoxButtons.OK, MessageBoxIcon.Information);


                ClearFields();
                //LoadNextStudentId();
            }
            catch (PostgresException pgEx) when (pgEx.SqlState == "23505")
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

            if (GetEmailExist.IsEmailExists(Email))
            {
                MessageBox.Show("Email Already Registered");
                EmailTextbox.Focus();
            }

        }

        string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

        private void EmailTextbox_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(EmailTextbox.Text, pattern))
            {

                errorProvider1.SetError(EmailTextbox, "Email should be in Right format");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void passCheck_CheckedChanged(object sender, EventArgs e)
        {
            bool check = passCheck.Checked;

            switch (check)
            {
                case true:
                    PassTextbox.UseSystemPasswordChar = false;
                    break;

                default:
                    PassTextbox.UseSystemPasswordChar = true;
                    break;

            }
        }

        private void ConfirmPass_CheckedChanged(object sender, EventArgs e)
        {
            bool check = ConfirmPass.Checked;

            switch (check)
            {
                case true:
                    ConfirmTextbox.UseSystemPasswordChar = false;
                    break;

                default:
                    ConfirmTextbox.UseSystemPasswordChar = true;
                    break;

            }
        }

        private void GenderTextbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
