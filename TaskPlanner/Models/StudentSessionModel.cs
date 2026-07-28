using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Models
{
    public static class StudentSessionModel
    {
        public static int FormNumber { get; set; }
        public static string StudentName { get; set; }
        public static int DepartmentId { get; set; }
        public static int ProgramId { get; set; }
        public static int CurrentSemester { get; set; }
    }
}
