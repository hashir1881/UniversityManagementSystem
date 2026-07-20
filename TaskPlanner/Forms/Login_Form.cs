using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using StudentPortal.Data;
using Npgsql;


namespace StudentPortal.Forms
{
    public partial class Login_Form : Form
    {
        // private readonly Database _database;

        public Login_Form() //Database database
        {
            InitializeComponent();
          
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool check = checkBox1.Checked;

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

        private void button1_Click(object sender, EventArgs e)
        {
            string EmailAddress = EmailTextbox.Text;
            string password = PassTextbox.Text;

            if (string.IsNullOrEmpty(EmailAddress) && string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Fill Both the Fields !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM SignUp_Student WHERE emailaddress = @emailaddress and password = @password";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("emailaddress", EmailAddress);
                        cmd.Parameters.AddWithValue("password", password);


                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                MessageBox.Show("Login Successfull !! ", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Login Failed !! ", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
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

