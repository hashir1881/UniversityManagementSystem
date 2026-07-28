using System;
using System.Windows.Forms;
using StudentPortal.Data;
using Npgsql;
using StudentPortal.Models;

namespace StudentPortal.Forms
{
    public partial class Login_Form : Form
    {
        public Login_Form()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            PassTextbox.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string emailAddress = EmailTextbox.Text.Trim();
            string password = PassTextbox.Text.Trim();

            if (string.IsNullOrEmpty(emailAddress) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Fill Both the Fields !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // ============ Step 1: Pehle check karo — Email Admin table mein hai? ============
                if (IsAdmin(emailAddress, password))
                {
                    //MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Admin_Dashboard adminDash = new Admin_Dashboard();
                    adminDash.Show();
                    this.Hide();
                    return;   // ⚠️ Yahan ruk jao — Student check karne ki zaroorat nahi
                }

                // ============ Step 2: Admin nahi mila, ab Student table check karo ============
                if (TryStudentLogin(emailAddress, password))
                {
                    //MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    StudentDashboard studentDash = new StudentDashboard();
                    studentDash.Show();
                    this.Hide();
                    return;
                }

                // ============ Step 3: Kahin bhi match nahi mila ============
                MessageBox.Show("Invalid Email or Password.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ============ Sirf ye check karta hai: "Kya ye Admin hai?" ============
        private bool IsAdmin(string email, string password)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM app_users WHERE email = @email AND password_hash = @password";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("email", email);
                    cmd.Parameters.AddWithValue("password", password);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        return reader.HasRows;   // true agar Admin table mein match mila
                    }
                }
            }
        }

        // ============ Student check + Session data set karna ============
        private bool TryStudentLogin(string email, string password)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM signup_student WHERE email_address = @email AND password = @password";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("email", email);
                    cmd.Parameters.AddWithValue("password", password);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            reader.Read();

                            string status = reader.GetString(reader.GetOrdinal("student_status"));

                            // ✅ Naya Check: Agar Student Graduated hai, login block karo
                            if (status == "Graduated")
                            {
                                reader.Close();
                                MessageBox.Show("You have graduated. Access to the Student Dashboard is no longer available.",
                                                "Graduated Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return false;   // Login fail treat karo, Dashboard na khule
                            }

                            // ✅ Bonus Suggestion: Suspended students ko bhi rokna chahiye
                            if (status == "Suspended")
                            {
                                reader.Close();
                                MessageBox.Show("Your account has been suspended. Please contact the administration.",
                                                "Account Suspended", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return false;
                            }

                            StudentSessionModel.FormNumber = reader.GetInt32(reader.GetOrdinal("formnumber"));
                            StudentSessionModel.StudentName = reader.GetString(reader.GetOrdinal("studentname"));
                            StudentSessionModel.DepartmentId = reader.GetInt32(reader.GetOrdinal("department_id"));
                            StudentSessionModel.ProgramId = reader.GetInt32(reader.GetOrdinal("program_id"));
                            StudentSessionModel.CurrentSemester = reader.GetInt32(reader.GetOrdinal("current_semester"));

                            return true;
                        }
                        return false;
                    }
                }
            }
        }

        private void PassTextbox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(PassTextbox.Text))
            {
                PassTextbox.Focus();
                errorProvider2.SetError(PassTextbox, "Please fill this field");
            }
            else
            {
                errorProvider2.Clear();
            }
        }

        private void userTextbox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(EmailTextbox.Text))
            {
                EmailTextbox.Focus();
                errorProvider1.SetError(EmailTextbox, "Please fill this field");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void SignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            StudentSignUp_Form signup = new StudentSignUp_Form();
            signup.Show();
        }
    }
}