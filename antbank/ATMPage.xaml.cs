using MySql.Data.MySqlClient;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace antbank
{
    public partial class ATMPage : Page
    {
        public ATMPage()
        {
            InitializeComponent();
        }

        private void BtnDeposit_Click(object sender, RoutedEventArgs e)
        {
            HandleTransaction(true); // true = wpłata
        }

        private void BtnWithdraw_Click(object sender, RoutedEventArgs e)
        {
            HandleTransaction(false); // false = wypłata
        }

        private void HandleTransaction(bool isDeposit)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Podaj poprawną kwotę, byczku.", "Błąd");
                return;
            }

            if (!isDeposit && Session.CurrentUser.Balance < amount)
            {
                MessageBox.Show("Brak środków na koncie.", "Błąd");
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    // Query dynamiczne w zależności od akcji (+ lub -)
                    string op = isDeposit ? "+" : "-";
                    string query = $"UPDATE users SET balance = balance {op} @amount WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@amount", amount);
                        cmd.Parameters.AddWithValue("@id", Session.CurrentUser.Id);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(isDeposit ? "Wpłacono pomyślnie!" : "Wypłacono pomyślnie!", "Sukces");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd bankomatu: " + ex.Message);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}