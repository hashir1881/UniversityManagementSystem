using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using StudentPortal.Data;
using StudentPortal.Helpers;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using StudentPortal.Models;

namespace StudentPortal.UserController
{
    public partial class ManageUniversityRecords : UserControl
    {
        private int? selectedProgramId = null;
        public ManageUniversityRecords()
        {
            InitializeComponent();
            //this.Load += ManageUniversityRecords_Load;
        }

        private void LoadDepartmentDropdown()
        {
            Deptcbm.DataSource = GetDepartment.GetAllDepartments();
            Deptcbm.DisplayMember = "DepartmentName";
            Deptcbm.ValueMember = "DepartmentId";
            Deptcbm.SelectedIndex = -1;
        }

        private void FormatGridColumn()
        {
            if (dataGridView.Columns["ProgramId"] != null)
                dataGridView.Columns["ProgramId"].Visible = false;

            if (dataGridView.Columns["DepartmentId"] != null)
                dataGridView.Columns["DepartmentId"].Visible = false;

            if (dataGridView.Columns["ProgramName"] != null)
                dataGridView.Columns["ProgramName"].HeaderText = "PROGRAMS";

            if (dataGridView.Columns["DepartmentName"] != null)
                dataGridView.Columns["DepartmentName"].HeaderText = "DEPARTMENTS";
        }


        private void LoadAllRecords()
        {
            try
            {
                dataGridView.DataSource = null;
                dataGridView.DataSource = GetProgram.GetAllProgram();
                FormatGridColumn();
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show("Error loading Records" + ex.Message);
                }
            }
        }

        private void ManageUniversityRecords_Load(object sender, EventArgs e)
        {
            Searchcbm.Items.Clear();
            Searchcbm.Items.Add("Select");
            Searchcbm.Items.Add("Search By Department");
            Searchcbm.Items.Add("Search By Program");
            Searchcbm.SelectedIndex = 0;

            LoadDepartmentDropdown();

            LoadAllRecords();


        }
        private void SetAutocompleteSource(List<string> suggestions)
        {
            AutoCompleteStringCollection collection = new AutoCompleteStringCollection();
            collection.AddRange(suggestions.ToArray());

            TextSearch.AutoCompleteCustomSource = collection;
        }

        private void ClearForm()
        {
            selectedProgramId = null;
            programTextbox.Clear();
            Deptcbm.SelectedIndex = -1;
            TextSearch.Clear();
        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            string programName = programTextbox.Text.Trim();

            if (string.IsNullOrEmpty(programName))
            {
                MessageBox.Show("Please enter a Program name");
                return;
            }

            if (Deptcbm.SelectedValue == null)
            {
                MessageBox.Show("Please select a Department"); return;
            }

            int dept = Convert.ToInt32(Deptcbm.SelectedValue);
            try
            {

                GetProgram.GetAddProgram.AddProgram(programName, dept);
                MessageBox.Show("Program Added Successfully!");
                ClearForm();
                LoadAllRecords();
            }
            catch (Npgsql.PostgresException pgEx) when (pgEx.SqlState == "23505")
            {
                MessageBox.Show("This Program already exists!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void Searchcbm_SelectedIndexChanged(object sender, EventArgs e)
        {
            TextSearch.Clear();

            if (Searchcbm.Text == "Search By Department")
            {
                SetAutocompleteSource(GetDepartment.GetAllDepartmentNames());
            }
            else if (Searchcbm.Text == "Search By Program")
            {
                SetAutocompleteSource(GetProgram.GetAllProgramNames());
            }
            else
            {
                SetAutocompleteSource(new List<string>());
                LoadAllRecords();
            }
        }

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex < 0) return;

            var Selected = (Program_Model)dataGridView.Rows[e.RowIndex].DataBoundItem;

            selectedProgramId = Selected.ProgramId;
            programTextbox.Text = Selected.ProgramName;
            Deptcbm.SelectedValue = Selected.departmentId;
        }

        private void TextSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = TextSearch.Text.Trim();

            try
            {
                if (string.IsNullOrEmpty(searchTerm))
                {
                    LoadAllRecords();   
                    return;
                }

                if (Searchcbm.Text == "Search By Department")
                {
                    dataGridView.DataSource = null;
                    dataGridView.DataSource = GetDepartment.SearchByDeaprtment(searchTerm);
                    FormatGridColumn();
                }
                else if (Searchcbm.Text == "Search By Program")
                {
                    dataGridView.DataSource = null;
                    dataGridView.DataSource = GetProgram.SearchByProgram(searchTerm);
                    FormatGridColumn();
                }
                else
                {
                    MessageBox.Show("Please select a search type first (Select by Department / Program).");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching: " + ex.Message);
            }
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (selectedProgramId == null)
            {
                MessageBox.Show("Please double-click a record first to select it.");
                return;
            }

            string programName = programTextbox.Text.Trim();

            if (string.IsNullOrEmpty(programName) || Deptcbm.SelectedValue == null)
            {
                MessageBox.Show("Please fill Program name and select a Department.");
                return;
            }

            int departmentid = Convert.ToInt32(Deptcbm.SelectedValue);

            var confirm = MessageBox.Show("Are you sure you want to delete this Program?",
                                           "Confirm Delete", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)

            { try
                {
                    GetProgram.GetUpdateProgram.UpdateProgram(selectedProgramId.Value, programName, departmentid);
                    MessageBox.Show("Program Updated Successfully");
                    ClearForm();
                    LoadAllRecords();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            if (selectedProgramId == null)
            {
                MessageBox.Show("Please double-click a record first to select it.");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this Program?",
                                            "Confirm Delete", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    GetProgram.GetDeleteProgram.DeleteProgram(selectedProgramId.Value);
                    MessageBox.Show("Program Deleted!");
                    ClearForm();
                    LoadAllRecords();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
