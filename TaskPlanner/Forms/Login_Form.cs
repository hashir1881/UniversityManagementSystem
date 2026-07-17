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
            // 1. The 'using var' guarantees conn.Dispose() and conn.Close() are called automatically
            //using var conn = new NpgsqlConnection("Host=localhost; Port=5432; Database=TaskPlanner; Username=postgres; Password=admin;");
            //conn.Open();

            //// 2. You MUST pass the connection to the command!
            //using var cmd = new NpgsqlCommand("SELECT * FROM Login_User", conn);

            //// 3. Using var guarantees the DataReader is closed when finished
            //using var dr = cmd.ExecuteReader();

            //if (dr.HasRows)
            //{
            //    DataTable dt = new DataTable();
            //    dt.Load(dr); // Excellent choice here. Very fast.
            //    dataGridView1.DataSource = dt;
            //}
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
            string Username = userTextbox.Text;
            string password = PassTextbox.Text;

            if (string.IsNullOrEmpty(Username) && string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Fill Both the Fields !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM Login_User WHERE Username = @username and password = @password";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("username", Username);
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

        private void Login_Form_Leave(object sender, EventArgs e)
        {
           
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
            if (string.IsNullOrEmpty(userTextbox.Text))
            {
                userTextbox.Focus();
                errorProvider1.SetError(userTextbox, "Please fill this field");
            }
            else
            {
                errorProvider1.Clear();
            }
        }
    }

}

