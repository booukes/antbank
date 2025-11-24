using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace antbank
{
    public partial class HistoryPage : Page
    {
        public HistoryPage()
        {
            InitializeComponent();
            LoadHistory();
        }

        public class TransactionItem
        {
            public int Id { get; set; }
            public string Date { get; set; }
            public string Type { get; set; }
            public string Description { get; set; }
            public string Amount { get; set; }
        }

        private void LoadHistory()
        {
            var list = new List<TransactionItem>();

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT t.id, t.amount, t.type, t.timestamp, t.sender_id, t.receiver_id, 
                               sender.username AS sender_name, 
                               receiver.username AS receiver_name
                        FROM transactions t
                        LEFT JOIN users sender ON t.sender_id = sender.id
                        LEFT JOIN users receiver ON t.receiver_id = receiver.id
                        WHERE t.sender_id = @myId OR t.receiver_id = @myId
                        ORDER BY t.timestamp DESC";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@myId", Session.CurrentUser.Id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int senderId = reader.IsDBNull(reader.GetOrdinal("sender_id")) ? 0 : reader.GetInt32("sender_id");
                                decimal amount = reader.GetDecimal("amount");
                                string type = reader.GetString("type");

                                string displayAmount;
                                string description;

                                if (senderId == Session.CurrentUser.Id)
                                {
                                    displayAmount = $"-{amount}";
                                    string receiverName = reader.IsDBNull(reader.GetOrdinal("receiver_name")) ? "Bankomat/Inne" : reader.GetString("receiver_name");
                                    description = type == "TRANSFER" ? $"Do: {receiverName}" : "Wypłata";
                                }
                                else
                                {
                                    displayAmount = $"+{amount}";
                                    string senderName = reader.IsDBNull(reader.GetOrdinal("sender_name")) ? "Bankomat/Inne" : reader.GetString("sender_name");
                                    description = type == "TRANSFER" ? $"Od: {senderName}" : "Wpłata";
                                }

                                list.Add(new TransactionItem
                                {
                                    Id = reader.GetInt32("id"),
                                    Date = reader.GetDateTime("timestamp").ToString("yyyy-MM-dd HH:mm"),
                                    Type = type,
                                    Description = description,
                                    Amount = displayAmount
                                });
                            }
                        }
                    }
                }

                dgHistory.ItemsSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd ładowania historii: " + ex.Message);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}