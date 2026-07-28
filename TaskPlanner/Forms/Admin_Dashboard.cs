using Npgsql;
using StudentPortal.Helpers;
using StudentPortal.UserController;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentPortal.Forms
{
    public partial class Admin_Dashboard : Form
    {
        public Admin_Dashboard()
        {
            InitializeComponent();
        }

        private void StudentBtn_Click(object sender, EventArgs e)
        {
            LoadControlInPanel(new StudentManageRecords());
        }

        private void TeacherBtn_Click(object sender, EventArgs e)
        {
            //LoadControlInPanel(new TeacherCardsControl());
        }

        private void CrudBtn_Click(object sender, EventArgs e)
        {
            LoadControlInPanel(new ManageUniversityRecords());
            //MessageBox.Show("Button Clicked!");

        }



        private void LoadControlInPanel(UserControl control)
        {
            panelLeft.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelLeft.Controls.Add(control);
        }



        private void Admin_Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void panelLeft_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
