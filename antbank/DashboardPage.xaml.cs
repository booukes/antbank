using antbank;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace antbank
{
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            DbHelper.RefreshUserData();

            if (Session.CurrentUser != null)
            {
                lblWelcome.Text = $"Cześć, {Session.CurrentUser.Username}!";
                lblAccountNum.Text = Session.CurrentUser.AccountNumber;
                lblBalance.Text = $"{Session.CurrentUser.Balance} PLN";
            }
        }

        private void BtnHistory_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HistoryPage());
        }

        private void BtnTransfer_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new TransferPage());
        }

        private void BtnATM_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ATMPage());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Session.Logout();
            NavigationService.Navigate(new LoginPage());
        }
    }
}