using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Models
{
    public class StudentCoursesModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public int CreditHours { get; set; }
        public int SemesterNumber { get; set; }

       
        public string Status { get; set; }   
        public decimal? Marks { get; set; }
        public decimal? AttendancePercentage { get; set; }
    }
}
