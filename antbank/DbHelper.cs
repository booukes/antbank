using MySql.Data.MySqlClient;
using System;

namespace antbank
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
    }

    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }

    public static class DbHelper
    {
        // Connection string do XAMPP-a (domyślny user: root, bez hasła)
        private static string connectionString = "Server=localhost;Database=antbank;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static void RefreshUserData()
        {
            if (Session.CurrentUser == null) return;

            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM users WHERE id = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", Session.CurrentUser.Id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Session.CurrentUser.Balance = reader.GetDecimal("balance");
                        }
                    }
                }
            }
        }
    }
}