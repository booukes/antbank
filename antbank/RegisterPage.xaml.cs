using MySql.Data.MySqlClient;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace antbank
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string user = txtRegUser.Text;
            string pass = txtRegPass.Password;
            string pin = txtRegPin.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) || pin.Length != 4)
            {
                MessageBox.Show("Wypełnij wszystko. PIN musi mieć 4 cyfry.", "Błąd");
                return;
            }

            // Generujemy bezpieczny hash hasła
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(pass);

            // Generujemy losowy numer konta (symulacja IBAN PL...)
            Random rnd = new Random();
            string accNumber = "PL" + rnd.NextInt64(1_000_000_000_000_000_000, 9_223_372_036_854_775_807).ToString();

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO users (username, account_number, password_hash, pin, balance) VALUES (@u, @a, @p, @pin, 0)";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", user);
                        cmd.Parameters.AddWithValue("@a", accNumber);
                        cmd.Parameters.AddWithValue("@p", passwordHash);
                        cmd.Parameters.AddWithValue("@pin", pin);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Konto założone! Możesz się zalogować.", "Sukces");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Coś poszło nie tak (może login zajęty?): " + ex.Message);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}