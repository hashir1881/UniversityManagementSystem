using StudentPortal.Helpers;
using StudentPortal.Models;
using StudentPortal.Resolvers;
using System;
using System.Windows.Forms;

namespace StudentPortal.Forms
{
    public partial class OtherUniversityVerification : Form
    {
        private ExternalStudentModel fetchedData = null;

        public OtherUniversityVerification()
        {
            InitializeComponent();
        }

        // ✅ Ye Form Load event se attach hona chahiye Designer mein
        private void OtherUniversityVerification_Load(object sender, EventArgs e)
        {
            LoadUniversiyDropDown();
        }

        private void LoadUniversiyDropDown()
        {
            universitydropdowncbm.DataSource = null;
            universitydropdowncbm.Items.Clear();
            universitydropdowncbm.Items.AddRange(new string[] { "Select", "IQRA UNIVERSITY", "SIR SYED UNIVERSITY" });
            universitydropdowncbm.SelectedIndex = 0;
        }

        private void Fetchbtn_Click(object sender, EventArgs e)
        {
            string studentName = stdnametextbox.Text.Trim();
            string email = EmailTextbox.Text.Trim();
            string selectedUniversity = universitydropdowncbm.Text;

            if (string.IsNullOrEmpty(studentName) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter Student Name and Email.");
                return;
            }

            if (selectedUniversity == "Select")
            {
                MessageBox.Show("Please select a University.");
                return;
            }

            try
            {
                IUniversityResolver resolver = UniversityResolver.GetResolver(selectedUniversity);
                ExternalStudentModel studentData = resolver.FetchStudentData(studentName, email);

                if (studentData == null)
                {
                    MessageBox.Show("No matching student record found in the selected university's database.");
                    return;
                }

                fetchedData = studentData;

                // ✅ Naya: Grid mein data dikhao
                DisplayInGrid(studentData);

                MessageBox.Show("Student record found! Review the details below and click 'Proceed to Signup'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching data: " + ex.Message);
            }
        }

        // ============ NAYA: Grid Mein Data Dikhana ============
        private void DisplayInGrid(ExternalStudentModel data)
        {
           
            var displayList = new List<ExternalStudentModel> { data };

            verificationDataGrid.DataSource = null;
            verificationDataGrid.DataSource = displayList;

            FormatGridColumns();
        }

        private void FormatGridColumns()
        {
            if (verificationDataGrid.Columns["StudentName"] != null)
                verificationDataGrid.Columns["StudentName"].HeaderText = "Student Name";

            if (verificationDataGrid.Columns["Gender"] != null)
                verificationDataGrid.Columns["Gender"].HeaderText = "Gender";

            if (verificationDataGrid.Columns["DateOfBirth"] != null)
            {
                verificationDataGrid.Columns["DateOfBirth"].HeaderText = "Date of Birth";
                verificationDataGrid.Columns["DateOfBirth"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }

            if (verificationDataGrid.Columns["PhoneNumber"] != null)
                verificationDataGrid.Columns["PhoneNumber"].HeaderText = "Phone Number";

            if (verificationDataGrid.Columns["Email"] != null)
                verificationDataGrid.Columns["Email"].HeaderText = "Email";
        }

       
        private void proceedsignbtn_Click(object sender, EventArgs e)
        {
            if (fetchedData == null)
            {
                MessageBox.Show("Please fetch and verify student data first.");
                return;
            }

            
            VerifiedStudentData.IsVerified = true;
            VerifiedStudentData.StudentName = fetchedData.StudentName;
            VerifiedStudentData.Gender = fetchedData.Gender;
            VerifiedStudentData.DateOfBirth = fetchedData.DateOfBirth;
            VerifiedStudentData.PhoneNumber = fetchedData.PhoneNumber;
            VerifiedStudentData.Email = fetchedData.Email;

            StudentSignUp_Form signupForm = new StudentSignUp_Form();
            signupForm.Show();
            this.Close();
        }
    }
}