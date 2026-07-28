using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Models
{
    public class StudentListModel
    {
        public int FormNumber { get; set;}
        public string StudentName { get; set;}
        public string Email_Address { get; set;}
        public string PhoneNumber { get; set;}
        public string DepartmentName { get; set;}
        public string ProgramName { get; set;}
        public int CurrentSemester { get; set;}
        public string StudentStatus { get; set;}
        public DateTime AdmissionDate { get; set;}



        public int DepartmentId { get; set;}
        public int ProgramId { get; set;}
        public DateTime DateOfBirth { get; set;}
        public string Gender { get; set;}
    }
}
