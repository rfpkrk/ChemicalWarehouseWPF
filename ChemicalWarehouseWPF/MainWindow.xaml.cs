using ChemicalWarehouseWPF;
using ChemicalWarehouseWPF.Models;
using ChemicalWarehouseWPF.Views;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ChemicalWarehouseWPF
{
    public partial class MainWindow : Window
    {
        private UserModel _currentUser;
        private DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();
            ShowLoginWindow();
            StartClock();
        }
        private void TxtGlobalSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = txtGlobalSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                txtStatus.Text = "Система готова";
                return;
            }

            txtStatus.Text = $"Поиск: {searchText}";
        }
        private void ShowLoginWindow()
        {
            var loginWindow = new LoginWindow();
            loginWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

            if (loginWindow.ShowDialog() == true)
            {
                _currentUser = loginWindow.CurrentUser;
                UpdateUserInfo();
                NavigateToReagents();
            }
            else
            {
                Application.Current.Shutdown();
            }
        }
        private void UpdateUserInfo()
        {
            if (_currentUser != null)
            {
                txtUserName.Text = _currentUser.FullName;
                txtUserRole.Text = _currentUser.RoleName;
                string initials = "";
                if (!string.IsNullOrEmpty(_currentUser.FirstName))
                    initials += _currentUser.FirstName[0];
                if (!string.IsNullOrEmpty(_currentUser.LastName))
                    initials += _currentUser.LastName[0];
                txtUserInitials.Text = initials;

                txtStatus.Text = $"Добро пожаловать, {_currentUser.ShortName}!";
            }
        }
        private void StartClock()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) =>
            {
                txtDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            };
            _timer.Start();
        }
        private void NavigateToReagents()
        {
            MainFrame.Navigate(new ReagentsView());
        }
        private void MenuReagents_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ReagentsView());
        }
        private void MenuBatches_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BatchesView());
        }
        private void MenuStock_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new StockView());
        }
        private void MenuExpiring_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ExpiringView());
        }
        private void MenuSuppliers_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SuppliersView());
        }
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти из системы?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _currentUser = null;
                ShowLoginWindow();
            }
        }
        protected override void OnClosed(EventArgs e)
        {
            _timer?.Stop();
            base.OnClosed(e);
        }
    }
}