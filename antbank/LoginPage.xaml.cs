using MySql.Data.MySqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation; 
using BCrypt.Net;

namespace antbank
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtPass.Password;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Wpisz dane, mordo.", "Błąd");
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM users WHERE username = @user";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", user);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string dbHash = reader.GetString("password_hash");

                                // Sprawdzamy czy hasło pasuje do hasha
                                if (BCrypt.Net.BCrypt.Verify(pass, dbHash))
                                {
                                    Session.CurrentUser = new User
                                    {
                                        Id = reader.GetInt32("id"),
                                        Username = reader.GetString("username"),
                                        AccountNumber = reader.GetString("account_number"),
                                        Balance = reader.GetDecimal("balance")
                                    };

                                    NavigationService.Navigate(new DashboardPage());
                                    return;
                                }
                            }
                        }
                    }
                }
                MessageBox.Show("Błędny login lub hasło.", "Error");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Błąd bazy: " + ex.Message);
            }
        }

        private void BtnGoToRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}