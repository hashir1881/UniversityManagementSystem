using Microsoft.VisualBasic.Devices;
using StudentPortal.Forms;
using StudentPortal.Helpers;
using StudentPortal.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentPortal.UserController
{
    public partial class RegistrationCourses : UserControl
    {

        //private int CurrentFormNumber;
        //private int CurrentProgramId;
        //private int CurrentSemester;


        private const int MinCourse = 4;
        private const int MaxCourse = 6;


        public RegistrationCourses()
        {
            InitializeComponent();
        }


        private void LoadCourses()
        {
            try
            {
               

                var AllCourses = GetCourses.GetCourseForStudent
                    (
                        StudentSessionModel.FormNumber,
                        StudentSessionModel.ProgramId

                    );

                var semesterCourses = AllCourses.Where(c => c.SemesterNumber == StudentSessionModel.CurrentSemester).ToList();

                var availableCourses = semesterCourses.Where(c => c.Status == null).ToList();

                var RegisteredCourses = semesterCourses.Where(c => c.Status == "Registered").ToList();

                AvailableCoursesdgv.DataSource = null;
                AvailableCoursesdgv.DataSource = availableCourses;
                FormatGridColumns(AvailableCoursesdgv);

                SelectedCoursesdgv.DataSource = null;
                SelectedCoursesdgv.DataSource = RegisteredCourses;
                FormatGridColumns(SelectedCoursesdgv);


                UpdateSelectedCountLabel(RegisteredCourses.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading courses: " + ex.Message);
            }
        }

        private void UpdateSelectedCountLabel(int Count)
        {
            Countlabel.Text = $"Selected Courses: {Count} / {MaxCourse} (Min {MinCourse} Required)";
            Countlabel.ForeColor = (Count < MinCourse) ? Color.Red : Color.DarkGreen;
        }


        private void FormatGridColumns(DataGridView grid)
        {
            if (grid.Columns["CourseId"] != null)
                grid.Columns["CourseId"].Visible = false;

            if (grid.Columns["SemesterNumber"] != null)
                grid.Columns["SemesterNumber"].Visible = false;

            if (grid.Columns["Marks"] != null)
                grid.Columns["Marks"].Visible = false;

            if (grid.Columns["AttendancePercentage"] != null)
                grid.Columns["AttendancePercentage"].Visible = false;

            if (grid.Columns["Status"] != null)
                grid.Columns["Status"].Visible = false;

            if (grid.Columns["CourseCode"] != null)
                grid.Columns["CourseCode"].HeaderText = "Code";

            if (grid.Columns["CourseName"] != null)
                grid.Columns["CourseName"].HeaderText = "Course Name";

            if (grid.Columns["CreditHours"] != null)
                grid.Columns["CreditHours"].HeaderText = "Credit Hrs";


        }

        private Panel CreateCourseCard(StudentCoursesModel course)
        {
            Panel card = new Panel
            {
                Width = 200,
                Height = 140,
                Margin = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle
            };


            if (course.Status == "Completed")
            {
                card.BackColor = Color.LightGreen;
            }
            else if (course.Status == "Registered")
            {
                card.BackColor = Color.LightCoral;
            }
            else
            {
                card.BackColor = Color.WhiteSmoke;
            }

            Label lblCode = new Label
            {
                Text = course.CourseCode,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };

            Label lblName = new Label
            {
                Text = course.CourseName,
                Location = new Point(10, 35),
                Width = 180,
                AutoSize = false
            };

            Label lblCredit = new Label
            {
                Text = "Credit Hours: " + course.CreditHours,
                Location = new Point(10, 70),
                AutoSize = true
            };

            card.Controls.Add(lblCode);
            card.Controls.Add(lblName);
            card.Controls.Add(lblCredit);


            if (course.Status == "Completed")
            {
                Label lblDone = new Label { Text = "✓ Completed", Location = new Point(10, 100), AutoSize = true, ForeColor = Color.DarkGreen };
                card.Controls.Add(lblDone);
            }
            else if (course.Status == "Registered")
            {
                Button btnDrop = new Button { Text = "Drop Course", Location = new Point(10, 100), Width = 120 };
                btnDrop.Click += (s, e) => DropCourse(course);
                card.Controls.Add(btnDrop);
            }
            else
            {
                Button btnSelect = new Button { Text = "Select Course", Location = new Point(10, 100), Width = 120 };
                btnSelect.Click += (s, e) => SelectCourse(course);
                card.Controls.Add(btnSelect);
            }

            return card;
        }


        private void SelectCourse(StudentCoursesModel course)
        {
            int currentCount = GetCourses.GetRegisteredCoursesCount(StudentSessionModel.FormNumber);

            if (currentCount >= MaxCourse)
            {
                MessageBox.Show($"You can register for a maximum of {MaxCourse} courses per semester.");
                return;
            }

            var confirm = MessageBox.Show($"Register for '{course.CourseName}'?", "Confirm Registration",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                GetCourses.RegisteredCourses(StudentSessionModel.FormNumber, course.CourseId, StudentSessionModel.CurrentSemester);
                MessageBox.Show("Course Registered Successfully!");
                LoadCourses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void DropCourse(StudentCoursesModel course)
        {
            int currentCount = GetCourses.GetRegisteredCoursesCount(StudentSessionModel.FormNumber);

            if (currentCount <= MinCourse)
            {
                MessageBox.Show($"You must have at least {MinCourse} registered courses. Cannot drop further.");
                return;
            }

            var confirm = MessageBox.Show($"Are you sure you want to drop '{course.CourseName}'?", "Confirm Drop",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                GetCourses.DropCourse(StudentSessionModel.FormNumber, course.CourseId);
                MessageBox.Show("Course Dropped Successfully!");
                LoadCourses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void RegistrationCourses_Load(object sender, EventArgs e)
        {
            semesterlbl.Text = "Semester : " + StudentSessionModel.CurrentSemester;
            LoadCourses();
        }

        private void Registerbtn_Click(object sender, EventArgs e)
        {
            if (AvailableCoursesdgv.CurrentRow == null)
            {
                MessageBox.Show("Please select a course from Available Courses first.");
                return;
            }

            var course = (StudentCoursesModel)AvailableCoursesdgv.CurrentRow.DataBoundItem;

            int CurrentCount = GetCourses.GetRegisteredCoursesCount(StudentSessionModel.FormNumber);

            if (CurrentCount >= MaxCourse)
            {
                MessageBox.Show($"You can register for a maximum of {MaxCourse} courses per semester.");
                return;
            }

            var confirm = MessageBox.Show($"Register for '{course.CourseName}'?", "Confirm Registration",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                GetCourses.RegisteredCourses(StudentSessionModel.FormNumber, course.CourseId, StudentSessionModel.CurrentSemester);
                MessageBox.Show("Course Registered Successfully!");
                LoadCourses();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void dropbtn_Click(object sender, EventArgs e)
        {
            if (SelectedCoursesdgv.CurrentRow == null)
            {
                MessageBox.Show("Please select a course from your Selected Courses first.");
                return;
            }

            var course = (StudentCoursesModel)SelectedCoursesdgv.CurrentRow.DataBoundItem;

            int currentCount = GetCourses.GetRegisteredCoursesCount(StudentSessionModel.FormNumber);

            if (currentCount <= MinCourse)
            {
                MessageBox.Show($"You must have at least {MinCourse} registered courses. Cannot drop further.");
                return;
            }

            var confirm = MessageBox.Show($"Are you sure you want to drop '{course.CourseName}'?", "Confirm Drop",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                GetCourses.DropCourse(StudentSessionModel.FormNumber, course.CourseId);
                MessageBox.Show("Course Dropped Successfully!");
                LoadCourses();   // Dono grids refresh — course Right se Left mein wapas chala jayega
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
