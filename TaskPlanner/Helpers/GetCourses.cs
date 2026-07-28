using Npgsql;
using StudentPortal.Data;
using StudentPortal.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StudentPortal.Helpers
{
    public class GetCourses
    {
        public static List<StudentCoursesModel> GetCourseForStudent(int form_Number, int ProgramId)
        {
            List<StudentCoursesModel> list = new List<StudentCoursesModel>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT c.Course_Id, c.course_name, c.course_code, c.credit_hours, c.semester_number,
       latest.status, latest.marks, latest.Attendace_Percentage
FROM course c
LEFT JOIN (
    SELECT DISTINCT ON (course_id) 
           course_id, status, marks, Attendace_Percentage
    FROM student_course
    WHERE form_number = @form_Number
    ORDER BY course_id, 
             CASE status 
                 WHEN 'Registered' THEN 1 
                 WHEN 'Completed' THEN 2 
                 WHEN 'Dropped' THEN 3 
             END,
             enroll_date DESC
) latest ON c.course_id = latest.course_id
WHERE c.program_id = @programId
ORDER BY c.semester_number, c.course_name;";


                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("form_Number", form_Number);
                    cmd.Parameters.AddWithValue("programId", ProgramId);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {

                        while (reader.Read())
                        {
                            list.Add(new StudentCoursesModel
                            {
                                CourseId = reader.GetInt32(0),
                                CourseName = reader.GetString(1),
                                CourseCode = reader.GetString(2),
                                CreditHours = reader.GetInt32(3),
                                SemesterNumber = reader.GetInt32(4),
                                Status = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Marks = reader.IsDBNull(6) ? (decimal?)null : reader.GetDecimal(6),
                                AttendancePercentage = reader.IsDBNull(7) ? (decimal?)null : reader.GetDecimal(7)
                            });

                        }
                    }
                    return list;
                }
            }
        }



        public static void RegisteredCourses(int form_Number, int CourseId, int SemesterNumber)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO student_course (form_number, course_id, semester, status)
                                  VALUES (@form_Number, @courseId, @semester, 'Registered')";


                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("form_Number", form_Number);
                    cmd.Parameters.AddWithValue("CourseId", CourseId);
                    cmd.Parameters.AddWithValue("semester", SemesterNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public static void DropCourse(int form_Number, int CourseId)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE student_course SET status = 'Dropped' 
                                  WHERE form_number = @form_Number AND course_id = @courseId AND status = 'Registered'";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("form_Number", form_Number);
                    cmd.Parameters.AddWithValue("courseId", CourseId);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public static int GetRegisteredCoursesCount(int form_Number)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"SELECT COUNT(*) FROM student_course WHERE form_Number = @Form_Number AND status = 'Registered'";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))

                {
                    cmd.Parameters.AddWithValue("Form_Number", form_Number);
                    return Convert.ToInt32(cmd.ExecuteScalar());

                }

            }

        }
    }
}