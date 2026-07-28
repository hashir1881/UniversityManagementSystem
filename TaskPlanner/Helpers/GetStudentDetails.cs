using Npgsql;
using StudentPortal.Data;
using StudentPortal.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace StudentPortal.Helpers
{
    public static class GetStudentDetails
    {

        private static StudentListModel MapReaderToStudent(NpgsqlDataReader reader)
        {
            return new StudentListModel
            {
                FormNumber = reader.GetInt32(0),
                StudentName = reader.GetString(1),
                Email_Address = reader.GetString(2),
                PhoneNumber = reader.GetString(3),
                DepartmentName = reader.GetString(4),
                ProgramName = reader.GetString(5),
                CurrentSemester = reader.GetInt32(6),
                StudentStatus = reader.GetString(7),
                AdmissionDate = reader.GetDateTime(8),
                DepartmentId = reader.GetInt32(9),
                ProgramId = reader.GetInt32(10),
                DateOfBirth = reader.GetDateTime(11),
                Gender = reader.GetString(12)
            };
        }
        public static List<StudentListModel> GetAllStudent()
        {
            List<StudentListModel> list = new List<StudentListModel>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"SELECT s.formnumber, s.studentname, s.email_address, s.phone_number,
                                         d.department_name, p.program_name,current_semester,
                                         s.student_status, s.admission_date, s.department_id, s.program_id,
                                         s.DOB, s.gender
                                  FROM signup_student s
                                  JOIN departments d ON s.department_id = d.department_id
                                  JOIN programs p ON s.program_id = p.program_id
                                  ORDER BY s.studentname";


                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapReaderToStudent(reader));

                    }
                }
            }
            return list;
        }




        public static List<StudentListModel> SearchStudent(string searchTerm)
        {
            List<StudentListModel> list = new List<StudentListModel>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"SELECT s.formnumber, s.studentname, s.email_address, s.phone_number,
                                         d.department_name, p.program_name, s.current_semester, 
                                         s.student_status, s.admission_date, s.department_id, s.program_id,
                                         s.DOB, s.gender
                                  FROM signup_student s
                                  JOIN departments d ON s.department_id = d.department_id
                                  JOIN programs p ON s.program_id = p.program_id
                                  WHERE s.studentname ILIKE @search OR s.email_address ILIKE @search
                                  ORDER BY s.studentname";


                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("search", "%" + searchTerm + "%");

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapReaderToStudent(reader));
                        }
                    }
                }

            }
            return list;
        }



        public static void UpdateStudent(string name, string Email, string Phone, int Department_id, int Program_id, int Semester, string status, int FormNumber)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE signup_student
                                SET studentname = @name, email_address = @email, phone_number = @phone,
                                 department_id = @deptId, program_id = @progId, 
                                  current_semester = @semester, student_status = @status
                                  WHERE formnumber = @formNumber";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("name", name);
                    cmd.Parameters.AddWithValue("email", Email);
                    cmd.Parameters.AddWithValue("phone", Phone);
                    cmd.Parameters.AddWithValue("deptId", Department_id);
                    cmd.Parameters.AddWithValue("progId", Program_id);
                    cmd.Parameters.AddWithValue("semester", Semester);
                    cmd.Parameters.AddWithValue("status", status);
                    cmd.Parameters.AddWithValue("formNumber", FormNumber);
                    cmd.ExecuteNonQuery();

                }
            }
        }


        public static void SoftDeleteStudent(int formNumber)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE signup_student SET student_status = 'Inactive' WHERE formnumber = @formNumber";



                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("formNumber", formNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public static Dictionary<string, int> GetStudentStats()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>
            {
                {"Total", 0}, {"Active", 0}, {"Inactive", 0}, {"Graduated",0}, {"Suspended",0}
            };

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT student_status, COUNT(*) FROM SignUp_Student GROUP BY student_status";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string status = reader.GetString(0).Trim();
                        long count = Convert.ToInt64(1);

                        if (stats.ContainsKey(status))
                        {
                            stats[status] = (int)count;
                        }

                        stats["Total"] += (int)count;
                    }
                }
                return stats;
            }

        }

        public static List<StudentListModel> GetStudentByStatus(string status)
        {
            List<StudentListModel> list = new List<StudentListModel>();
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"SELECT s.formnumber, s.studentname, s.email_address, s.phone_number,
                                 d.department_name, p.program_name, s.current_semester, 
                                 s.student_status, s.admission_date, s.department_id, s.program_id,
                                 s.DOB, s.gender
                          FROM signup_student s
                          JOIN departments d ON s.department_id = d.department_id
                          JOIN programs p ON s.program_id = p.program_id
                          WHERE s.student_status = @status
                          ORDER BY s.studentname";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("status", status);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapReaderToStudent(reader));
                        }
                    }
                }
            }
            return list;

        }


        public static Bitmap GenerateIDCard(StudentListModel student)
        {
            int width = 400;
            int height = 250;

            Bitmap card = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(card)) 
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                // Step 2: Background color
                g.Clear(Color.White);

                // Step 3: Border
                using (Pen borderPen = new Pen(Color.FromArgb(41, 128, 185), 3))
                {
                    g.DrawRectangle(borderPen, 1, 1, width - 3, height - 3);
                }

                // Step 4: Header banner (University name ke liye)
                using (Brush headerBrush = new SolidBrush(Color.FromArgb(41, 128, 185)))
                {
                    g.FillRectangle(headerBrush, 0, 0, width, 40);
                }

                using (Font headerFont = new Font("Segoe UI", 12, FontStyle.Bold))
                using (Brush whiteBrush = new SolidBrush(Color.White))
                {
                    g.DrawString("STUDENT PORTAL UNIVERSITY", headerFont, whiteBrush, 15, 10);
                }

                // Step 5: Avatar circle (photo ki jagah -- naam ka pehla letter)
                using (Brush avatarBrush = new SolidBrush(Color.FromArgb(52, 152, 219)))
                {
                    g.FillEllipse(avatarBrush, 15, 55, 70, 70);
                }

                string initial = student.StudentName.Length > 0 ? student.StudentName[0].ToString().ToUpper() : "?";
                using (Font initialFont = new Font("Segoe UI", 24, FontStyle.Bold))
                using (Brush whiteBrush = new SolidBrush(Color.White))
                {
                    SizeF textSize = g.MeasureString(initial, initialFont);
                    g.DrawString(initial, initialFont, whiteBrush,
                        15 + (70 - textSize.Width) / 2,
                        55 + (70 - textSize.Height) / 2);
                }

                // Step 6: Student ki details text ki tarah likhna
                using (Font labelFont = new Font("Segoe UI", 8, FontStyle.Bold))
                using (Font valueFont = new Font("Segoe UI", 9))
                using (Brush grayBrush = new SolidBrush(Color.Gray))
                using (Brush blackBrush = new SolidBrush(Color.Black))
                {
                    int textX = 100;
                    int y = 55;

                    g.DrawString(student.StudentName, new Font("Segoe UI", 12, FontStyle.Bold), blackBrush, textX, y);
                    y += 25;

                    g.DrawString("Reg No: ", labelFont, grayBrush, textX, y);
                    g.DrawString(student.FormNumber.ToString(), valueFont, blackBrush, textX + 55, y);
                    y += 20;

                    g.DrawString("Dept: ", labelFont, grayBrush, textX, y);
                    g.DrawString(student.DepartmentName, valueFont, blackBrush, textX + 40, y);
                    y += 20;

                    g.DrawString("Program: ", labelFont, grayBrush, textX, y);
                    g.DrawString(student.ProgramName, valueFont, blackBrush, textX + 60, y);
                    y += 20;

                    g.DrawString("Email: ", labelFont, grayBrush, textX, y);
                    g.DrawString(student.Email_Address, valueFont, blackBrush, textX + 42, y);
                }

                // Step 7: Footer line
                using (Pen footerPen = new Pen(Color.LightGray, 1))
                {
                    g.DrawLine(footerPen, 15, height - 30, width - 15, height - 30);
                }

                using (Font footerFont = new Font("Segoe UI", 7))
                using (Brush grayBrush = new SolidBrush(Color.Gray))
                {
                    g.DrawString("This card is property of Student Portal University. If found, please return.",
                        footerFont, grayBrush, 15, height - 22);
                }
            }

            return card;
        }

        public static void SaveIdCardAsImage(Bitmap card, string filePath)
        {
            card.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}