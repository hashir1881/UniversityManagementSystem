//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Data;
//using Npgsql; // The library we just installed


//namespace TaskPlanner.Data
//{
//    public class Database
//    {
//        private readonly string _ConnectionString;
        
//        public Database(string connectionString)
//        {
//            _ConnectionString = connectionString;
//        }
//        public DataTable ExecuteQuery(string query)
//        {
//            // We don't rewrite the database logic! We just pass the query 
//            // to Method 2 and tell it there are 'null' (zero) parameters.
//            return ExecuteQuery(query, null);
//        }

//        // ====================================================================
//        // METHOD 2: Query WITH Parameters (The Main Engine)
//        // ====================================================================
//        public DataTable ExecuteQuery(string query, Dictionary<string, object> parameters)
//        {
//            DataTable dataTable = new DataTable();

//            try
//            {
//                using var connection = new NpgsqlConnection(_ConnectionString);
//                connection.Open();

//                using var command = new NpgsqlCommand(query, connection);

//                // If parameters were provided, attach them securely
//                if (parameters != null)
//                {
//                    foreach (var param in parameters)
//                    {
//                        // DBNull.Value ensures that if a C# variable is null, 
//                        // the database properly receives a SQL NULL instead of crashing.
//                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
//                    }
//                }

//                using var adapter = new NpgsqlDataAdapter(command);
//                adapter.Fill(dataTable);
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"Query Execution Error: {ex.Message}");
//            }

//            return dataTable;
//        }
//        public bool TestConnection()
//        {
//            using (NpgsqlConnection connection = new NpgsqlConnection(_ConnectionString))

//                try

//                {
//                    connection.Open();
//                    Console.WriteLine($"Success! Connected to PostgreSQL version: {connection.PostgreSqlVersion}");
//                    return true;
//                }
//                catch (Exception ex) 
//                {
//                    Console.WriteLine($"Database Connection Failed: {ex.Message}");
//                    return false;
//                }

//    }
 
//}}
