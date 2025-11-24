using antbank;
using MySql.Data.MySqlClient;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace antbank
{
    public partial class TransferPage : Page
    {
        public TransferPage()
        {
            InitializeComponent();
        }

        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            string recipientName = txtRecipient.Text;
            // Walidacja kwoty
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Kwota jest niepoprawna.", "Błąd");
                return;
            }

            if (recipientName == Session.CurrentUser.Username)
            {
                MessageBox.Show("Nie możesz przelać pieniędzy sam sobie.", "Błąd");
                return;
            }

            if (Session.CurrentUser.Balance < amount)
            {
                MessageBox.Show("Masz za mało pieniędzy na ten przelew.", "Błąd");
                return;
            }

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                // TRANSAKCJA
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Sprawdź czy odbiorca istnieje i weź jego ID
                        int recipientId = 0;
                        string checkQuery = "SELECT id FROM users WHERE username = @user";
                        using (var cmdCheck = new MySqlCommand(checkQuery, conn, transaction))
                        {
                            cmdCheck.Parameters.AddWithValue("@user", recipientName);
                            var result = cmdCheck.ExecuteScalar();

                            if (result == null) throw new Exception("Nie znaleziono takiego użytkownika.");
                            recipientId = Convert.ToInt32(result);
                        }

                        // 2. Usuń pieniądze wysyłającemu
                        string subtractQuery = "UPDATE users SET balance = balance - @amount WHERE id = @myId";
                        using (var cmdSub = new MySqlCommand(subtractQuery, conn, transaction))
                        {
                            cmdSub.Parameters.AddWithValue("@amount", amount);
                            cmdSub.Parameters.AddWithValue("@myId", Session.CurrentUser.Id);
                            cmdSub.ExecuteNonQuery();
                        }

                        // 3. Dodaj pieniądze odbiorcy
                        string addQuery = "UPDATE users SET balance = balance + @amount WHERE id = @recId";
                        using (var cmdAdd = new MySqlCommand(addQuery, conn, transaction))
                        {
                            cmdAdd.Parameters.AddWithValue("@amount", amount);
                            cmdAdd.Parameters.AddWithValue("@recId", recipientId);
                            cmdAdd.ExecuteNonQuery();
                        }

                        // 4. Zapisz to w historii transakcji
                        string historyQuery = @"INSERT INTO transactions (sender_id, receiver_id, amount, type, timestamp) 
                                                VALUES (@senderId, @receiverId, @amount, 'TRANSFER', NOW())";
                        using (var cmdHist = new MySqlCommand(historyQuery, conn, transaction))
                        {
                            cmdHist.Parameters.AddWithValue("@senderId", Session.CurrentUser.Id);
                            cmdHist.Parameters.AddWithValue("@receiverId", recipientId);
                            cmdHist.Parameters.AddWithValue("@amount", amount);
                            cmdHist.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        MessageBox.Show($"Przelew {amount} PLN do {recipientName} wysłany!", "Sukces");
                        NavigationService.GoBack();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Błąd przelewu: " + ex.Message);
                    }
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}