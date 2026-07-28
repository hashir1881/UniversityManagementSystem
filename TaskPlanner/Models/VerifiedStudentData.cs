using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Models
{
    public class VerifiedStudentData
    {
        public static bool IsVerified { get; set; } = false;
        public static string StudentName { get; set; }
        public static string Gender { get; set; }
        public static DateTime DateOfBirth { get; set; }
        public static string PhoneNumber { get; set; }
        public static string Email { get; set; }



        public static void ClearVerifiedForm()
        {
            IsVerified = false;
            StudentName = null;
            Gender = null;
            DateOfBirth = default;
            PhoneNumber = null;
            Email = null;
        }
    }
 } 
