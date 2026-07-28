using Npgsql;
using Npgsql.Internal;
using StudentPortal.Data;
using StudentPortal.Helpers;
using StudentPortal.Models;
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
            LoadDepartmentDropdown();


        }


        private void LoadDepartmentDropdown()
        {

            try
            {
                DepartTextbox.DisplayMember = "DepartmentName";
                DepartTextbox.ValueMember = "DepartmentId";
                DepartTextbox.DataSource = GetDepartment.GetAllDepartments();


                DepartTextbox.SelectedIndex = -1;

                ProgramTextbox.DataSource = null;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Departments: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            NameTextbox.Clear();
            PhoneTextbox.Clear();
            EmailTextbox.Clear();
            GenderTextbox.SelectedIndex = -1;
            ProgramTextbox.SelectedIndex = -1;
            ProgramTextbox.DataSource = null;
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
            //string Program = ProgramTextbox.Text;
            //string Department = DepartTextbox.Text;
            string password = PassTextbox.Text;


            if (string.IsNullOrEmpty(studentName) ||
                string.IsNullOrEmpty(Phone_num) ||
                string.IsNullOrEmpty(Email) ||
                string.IsNullOrEmpty(Gender) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please Fill All the Fields");
                return;
            }


            if (DepartTextbox.SelectedValue == null)
            {
                MessageBox.Show("Please Select a Department"); return;
            }

            if (ProgramTextbox.SelectedValue == null)
            {
                MessageBox.Show("Please Select a Program"); return;
            }


            int selectedDeptId = Convert.ToInt32(DepartTextbox.SelectedValue);
            int selectedProgramId = Convert.ToInt32(ProgramTextbox.SelectedValue);

            if (!GetValidDOB.IsDOBValid(dateTimePicker1.Value.Date))
            {
                return;
            }
            try
            {
                int FormNumber = GetInsertStudent.InsertStudent(studentName, DOB, Gender, Phone_num, selectedDeptId, selectedProgramId,
                                                       Email, password);

                MessageBox.Show($"Sign Up Successful! Your Roll Number is: {FormNumber}", "Assigned RollNumber", MessageBoxButtons.OK, MessageBoxIcon.Information);


                ClearFields();
                VerifiedStudentData.ClearVerifiedForm();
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
            if (PassTextbox.Text != ConfirmTextbox.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }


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



        private void DepartTextbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DepartTextbox.SelectedValue == null) return;

            if (!(DepartTextbox.SelectedValue is int deptId))
                return;

            int selectedDeprt = Convert.ToInt32(DepartTextbox.SelectedValue);

            try
            {
                ProgramTextbox.DataSource = GetProgramsByDepartment.ProgramsByDepartment(selectedDeprt);
                ProgramTextbox.DisplayMember = "ProgramName";
                ProgramTextbox.ValueMember = "ProgramId";
                ProgramTextbox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show("Error Loading Program" + ex.Message);
                }
            }
        }

        private void StudentSignUp_Form_Load(object sender, EventArgs e)
        {
            LoadDepartmentDropdown();
            if (VerifiedStudentData.IsVerified)
            {
                PreFillFromVerifiedData();
            }
        }

        private void PreFillFromVerifiedData()
        {
            NameTextbox.Text = VerifiedStudentData.StudentName;
            GenderTextbox.Text = VerifiedStudentData.Gender;
            dateTimePicker1.Value = VerifiedStudentData.DateOfBirth;
            PhoneTextbox.Text = VerifiedStudentData.PhoneNumber;
            EmailTextbox.Text = VerifiedStudentData.Email;


            NameTextbox.ReadOnly = true;
            GenderTextbox.Enabled = false;
            dateTimePicker1.Enabled = false;
            PhoneTextbox.ReadOnly = true;
            EmailTextbox.ReadOnly = true;


        
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login_Form login = new Login_Form();
            login.Show();
            StudentSignUp_Form form = new StudentSignUp_Form();
            form.Hide();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OtherUniversityVerification form = new OtherUniversityVerification();
            form.Show();

            StudentSignUp_Form form2 = new StudentSignUp_Form();
            form2.Hide();
        }
    }
}
