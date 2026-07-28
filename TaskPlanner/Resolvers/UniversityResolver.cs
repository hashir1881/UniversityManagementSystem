using StudentPortal.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Resolvers
{
    public interface IUniversityResolver
    {
        ExternalStudentModel FetchStudentData(string studentName, string Email);
    }
}
