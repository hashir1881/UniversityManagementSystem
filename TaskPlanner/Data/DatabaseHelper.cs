using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentPortal.Data
{
    public class DatabaseHelper
    {
        private static readonly string connectionString =
            "Host=localhost; Port=5432; Database=StudentPortal; Username=postgres; Password=admin;";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }

}
