using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using StudentPortal.Helpers;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using StudentPortal.Models;

namespace StudentPortal.UserController
{
    public partial class StudentManageRecords : UserControl
    {
        private int? selectedFormNumber = null;
        public StudentManageRecords()
        {
            InitializeComponent();
        }

        private void LoadDropDown()
        {
            DepartmentCbm.DisplayMember = "DepartmentName";
            DepartmentCbm.ValueMember = "DepartmentId";

            DepartmentCbm.DataSource = GetDepartment.GetAllDepartments();
            DepartmentCbm.SelectedIndex = -1;


            StatusCbm.Items.Clear();
            StatusCbm.Items.AddRange(new string[] { "Active", "Inactive", "Graduated", "Suspended" });

            filtercbm.Items.Clear();
            filtercbm.Items.AddRange(new string[] { "All Students", "Active", "Inactive", "Graduated", "Suspended" });
            filtercbm.SelectedIndex = 0;
        }

        private void StatusHighlighting()
        {
            foreach (DataGridViewRow row in StudentDataGrid.Rows)
            {
                var Student = (StudentListModel)row.DataBoundItem;

                if (Student.StudentStatus?.Trim().Equals("Inactive", StringComparison.OrdinalIgnoreCase) == true)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }
        }
        private void LoadStudents(int? highlightFormNumber = null)
        {
            try
            {
                StudentDataGrid.DataSource = null;
                StudentDataGrid.DataSource = GetStudentDetails.GetAllStudent();
                StatusHighlighting();



                if (highlightFormNumber != null)
                {
                    foreach (DataGridViewRow row in StudentDataGrid.Rows)
                    {
                        var student = (StudentListModel)row.DataBoundItem;
                        if (student.FormNumber == highlightFormNumber)
                        {
                            row.Selected = true;
                            StudentDataGrid.FirstDisplayedScrollingRowIndex = row.Index;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Student" + ex.Message);
            }
        }

        private void LoadStats()
        {
            var stats = GetStudentDetails.GetStudentStats();
            iblTotal.Text = "Total : " + stats["Total"];
            iblActive.Text = "Active : " + stats["Active"];
            iblInActive.Text = "InActive : " + stats["Inactive"];
            iblGraduated.Text = "Graduated : " + stats["Graduated"];
            iblSuspended.Text = "Suspended : " + stats["Suspended"];
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrEmpty(StudentTextbox.Text) ||
               string.IsNullOrEmpty(PhoneTextbox.Text) ||
               string.IsNullOrEmpty(EmailTextbox.Text) ||
               DepartmentCbm.SelectedValue == null ||
               ProgramCbm.SelectedValue == null ||
               string.IsNullOrEmpty(SemesterCbm.Text) ||
               string.IsNullOrEmpty(StatusCbm.Text))
            {
                MessageBox.Show("Please Fill all the Fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            selectedFormNumber = null;
            FormNumTextbox.Clear();
            StudentTextbox.Clear();
            EmailTextbox.Clear();
            PhoneTextbox.Clear();
            DepartmentCbm.SelectedIndex = -1;
            ProgramCbm.DataSource = null;
            ProgramCbm.SelectedIndex = -1;
            GenderCbm.SelectedIndex = -1;
            SemesterCbm.Text = "";
            StatusCbm.SelectedIndex = -1;
            SearchTextbox.Clear();
            AdmissionTextbox.Clear();
        }

        private void StudentManageRecords_Load(object sender, EventArgs e)
        {
            LoadDropDown();
            LoadStudents();
            LoadStats();

        }

        private void DepartmentCbm_TextChanged(object sender, EventArgs e)
        {
            string SearchTerm = SearchTextbox.Text.Trim();

            try
            {
                StudentDataGrid.DataSource = null;

                if (string.IsNullOrEmpty(SearchTerm))
                {
                    StudentDataGrid.DataSource = GetStudentDetails.GetAllStudent();
                }
                else
                {
                    StudentDataGrid.DataSource = GetStudentDetails.SearchStudent(SearchTerm);
                    StatusHighlighting();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Seaching " + ex.Message);
            }

        }

        private void StudentDataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var selected = (StudentListModel)StudentDataGrid.Rows[e.RowIndex].DataBoundItem;

            selectedFormNumber = selected.FormNumber;
            FormNumTextbox.Text = selectedFormNumber.ToString();
            StudentTextbox.Text = selected.StudentName;
            EmailTextbox.Text = selected.Email_Address;
            PhoneTextbox.Text = selected.PhoneNumber;
            DepartmentCbm.SelectedValue = selected.DepartmentId;
            ProgramCbm.SelectedValue = selected.ProgramId;
            SemesterCbm.Text = selected.CurrentSemester.ToString();
            StatusCbm.Text = selected.StudentStatus;
            AdmissionTextbox.Text = selected.AdmissionDate.ToString(("yyyy-MM-dd"));
            GenderCbm.Text = selected.Gender;


        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (selectedFormNumber == null)
            {
                MessageBox.Show("Please double-click a student first to select them.");
                return;
            }

            if (!ValidateFields()) return;

            var confirm = MessageBox.Show("Are you sure you want to update this student's record?",
                                        "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            try
            {
                int deptid = Convert.ToInt32(DepartmentCbm.SelectedValue);
                int programid = Convert.ToInt32(ProgramCbm.SelectedValue);
                int Semester = Convert.ToInt32(SemesterCbm.Text);


                GetStudentDetails.UpdateStudent(StudentTextbox.Text.Trim(), EmailTextbox.Text.Trim(), PhoneTextbox.Text.Trim(), deptid, programid, Semester, StatusCbm.Text, selectedFormNumber.Value);
                MessageBox.Show("Student Updated Successfully!");
                ClearForm();
                LoadStudents();
                LoadStats();


            }
            catch (Npgsql.PostgresException pgEx) when (pgEx.SqlState == "23505")
            {
                MessageBox.Show("This Email is already used by another student!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            if (selectedFormNumber == null)
            {
                MessageBox.Show("Please double-click a student first to select them."); return;
            }

            var confirm = MessageBox.Show($"Are you sure you want to deactivate '{StudentTextbox.Text}'? This will mark them as Inactive (record is preserved)", "Confirm Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                GetStudentDetails.SoftDeleteStudent(selectedFormNumber.Value);
                MessageBox.Show("Student marked as Inactive.");
                ClearForm();
                LoadStudents();
                LoadStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void SearchTextbox_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = SearchTextbox.Text.Trim();

            try
            {
                StudentDataGrid.DataSource = null;

                if (string.IsNullOrEmpty(searchTerm))
                    StudentDataGrid.DataSource = GetStudentDetails.GetAllStudent();
                else
                    StudentDataGrid.DataSource = GetStudentDetails.SearchStudent(searchTerm);

                StatusHighlighting();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching: " + ex.Message);
            }

        }

        private void DepartmentCbm_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (DepartmentCbm.SelectedValue == null) return;

            //int departid = Convert.ToInt32(DepartmentCbm.SelectedValue);
            //ProgramCbm.DataSource = GetProgramsByDepartment.ProgramsByDepartment(departid);
            //ProgramCbm.DisplayMember = "ProgramName";
            //ProgramCbm.ValueMember = "ProgramId";

            if (DepartmentCbm.SelectedItem == null)
                return;

            Department_Model department = DepartmentCbm.SelectedItem as Department_Model;

            if (department == null)
                return;

            int departId = department.DepartmentId;

            ProgramCbm.DataSource = GetProgramsByDepartment.ProgramsByDepartment(departId);
            ProgramCbm.DisplayMember = "ProgramName";
            ProgramCbm.ValueMember = "ProgramId";
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadDropDown();
            LoadStats();
        }

        private void GenderCbm_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void filtercbm_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                StudentDataGrid.DataSource = null;

                if (filtercbm.Text == "All Students")
                {
                    StudentDataGrid.DataSource = GetStudentDetails.GetAllStudent();
                }
                else
                {
                    StudentDataGrid.DataSource = GetStudentDetails.GetStudentByStatus(filtercbm.Text);
                }

                StatusHighlighting();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filtering: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedFormNumber == null)
            {
                MessageBox.Show("Please double-click a student first to select them.");
                return;
            }

            try
            {
                // Step 1: Grid se currently selected student ki poori info dobara nikalo
                var selected = (StudentListModel)StudentDataGrid.CurrentRow.DataBoundItem;

                // Step 2: Card generate karo
                Bitmap card = GetStudentDetails.GenerateIDCard(selected);

                // Step 3: Preview dikhao ek naye Form mein
                ShowIdCardPreview(card, selected.StudentName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating ID Card: " + ex.Message);
            }
        }



        private void ShowIdCardPreview(Bitmap card, string studentName)
        {
            Form previewForm = new Form
            {
                Text = "ID Card Preview - " + studentName,
                Width = 450,
                Height = 380,
                StartPosition = FormStartPosition.CenterParent
            };

            PictureBox pictureBox = new PictureBox
            {
                Image = card,
                SizeMode = PictureBoxSizeMode.CenterImage,
                Dock = DockStyle.Top,
                Height = 260
            };

            Button btnSave = new Button
            {
                Text = "Save as Image",
                Dock = DockStyle.Bottom,
                Height = 40
            };

            btnSave.Click += (s, ev) =>
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "PNG Image|*.png";
                    saveDialog.FileName = studentName.Replace(" ", "_") + "_IDCard.png";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        GetStudentDetails.SaveIdCardAsImage(card, saveDialog.FileName);
                        MessageBox.Show("ID Card saved successfully!");
                    }
                }
            };

            previewForm.Controls.Add(pictureBox);
            previewForm.Controls.Add(btnSave);
            previewForm.ShowDialog();
        }
    }
}