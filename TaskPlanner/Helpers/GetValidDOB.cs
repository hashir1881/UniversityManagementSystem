using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public static class GetValidDOB
    {
        public static bool IsDOBValid(DateTime DOB)
        {
           
            if (DOB >= DateTime.Today)
            {
                MessageBox.Show("Invalid Date of Birth. You cannot be born in the future!", "Validation Error");
                return false;
            }

            int age = DateTime.Today.Year - DOB.Year;
            if (DOB.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < 18)
            {
                MessageBox.Show("You must be at least 18 years old to register.", "Validation Error");
                return false;
            }
            return true;
        }
    }
}
