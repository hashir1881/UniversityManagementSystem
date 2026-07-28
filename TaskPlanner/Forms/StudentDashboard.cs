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
    public partial class StudentDashboard : Form
    {
        public StudentDashboard()
        {
            InitializeComponent();
        }

        private void LoadControlInPanel(UserControl control)
        {
            PanelLeft.Controls.Clear();
            control.Dock = DockStyle.Fill;
            PanelLeft.Controls.Add(control);
        }

        private void RegisteredforCoursesbtn_Click(object sender, EventArgs e)
        {
            LoadControlInPanel(new RegistrationCourses());
        }
    }
}
