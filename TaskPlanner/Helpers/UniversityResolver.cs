using StudentPortal.Resolvers;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Helpers
{
    public class UniversityResolver
    {
         public static IUniversityResolver GetResolver(string UniversityName)
        {
            switch (UniversityName)
            {
                case "IQRA UNIVERSITY":
                    return new GetIqraResolver();

                case "SIR SYED UNIVERSITY":
                    return new SirsyedResolver();

                default:
                    throw new Exception("No resolver found for this university.");
            }
        }
    }
}
