using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Models
{
    public class ExternalStudentModel
    {
        public string StudentName { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public string Department { get; set; }
        public string Programs { get; set; }
        public decimal CGPA { get; set; }
    }
}
