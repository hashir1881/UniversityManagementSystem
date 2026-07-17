//using Microsoft.VisualBasic.ApplicationServices;
//using Npgsql;
//using System;
//using System.Collections.Generic;
//using System.Reflection.Metadata.Ecma335;
//using System.Text;
//using TaskPlanner.Helpers;
//using TaskPlanner.Models;
//using static System.ComponentModel.Design.ObjectSelectorEditor;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

//namespace TaskPlanner.Data
//{
//    public class UserRepository
//    {
//        public static bool CreateUser(string Username, string plainPassword)
//        {
//            string HashPassword = PasswordHelper.HashPassword(plainPassword);
//            using (var conn = DatabaseHelper.GetConnection())
//            {
//                conn.Open();
//                string query = "INSERT INTO Login_User(USERNAME, PASS_HASH) VALUES (@Username,@password)";

//                using (var cmd = new NpgsqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("username", Username);
//                    cmd.Parameters.AddWithValue("password", HashPassword);
//                    cmd.ExecuteNonQuery();
//                }
//            }
//            return true;
//        }
        

//        public static bool ValidateUser(string Username, string password)
//        {
            
//            using(var conn = DatabaseHelper.GetConnection())
//            {
//                conn.Open();
//                string query = "SELECT id, username, pass_hash FROM users WHERE username = @username AND pass_hash=@password";
//            }
//            return true;
//        }
//    }


//        //public static Login_User ValidateUser(string Username, string plainPasswrod)
//        //{
//        //    using (var conn = DatabaseHelper.GetConnection())
//        //    {
//        //        conn.Open();
//        //        string query = "SELECT id, username, pass_hash FROM Login_User WHERE username = @username";

//        //        using (var cmd = new NpgsqlCommand(query, conn))
//        //        {
//        //            cmd.Parameters.AddWithValue("username", Username);

//        //            using (var reader = cmd.ExecuteReader())
//        //            {
//        //                if (reader.Read())
//        //                {
//        //                    string storehash = reader.GetString(reader.GetOrdinal("pass_hash"));

//        //                    if (PasswordHelper.VerifyPassword(plainPasswrod, storehash))
//        //                    {
//        //                        return new Login_User
//        //                        {
//        //                            Id = reader.GetInt32(reader.GetOrdinal("id")),
//        //                            Username = reader.GetString(reader.GetOrdinal("Username")),
//        //                            PasswordHash = storehash
//        //                        };
//        //                    }
//        //                }
//        //            }
//        //        }
               
//        //    }
//        //    return null;


   
//}
    
