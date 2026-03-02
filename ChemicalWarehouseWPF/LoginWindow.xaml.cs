using ChemicalWarehouseWPF.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ChemicalWarehouseWPF
{
    public partial class LoginWindow : Window
    {
        public UserModel CurrentUser { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();

            // Способ 1: Устанавливаем позицию по центру экрана
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            // Способ 2: Дополнительно центрируем после загрузки (на случай если WindowStyle="None" мешает)
            this.Loaded += (sender, e) =>
            {
                CenterWindowOnScreen();
            };

            txtUsername.Focus();
        }

        /// <summary>
        /// Принудительное центрирование окна на экране
        /// </summary>
        private void CenterWindowOnScreen()
        {
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;
            double windowWidth = this.Width;
            double windowHeight = this.Height;

            this.Left = (screenWidth - windowWidth) / 2;
            this.Top = (screenHeight - windowHeight) / 2;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Ошибка ввода", "Введите логин и пароль", MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var context = new ChemicalWarehouseDBEntities3())
                {
                    var user = context.Users
                        .FirstOrDefault(u => u.Username == username
                                          && u.Password == password
                                          && u.IsActive == true);

                    if (user != null)
                    {
                        var role = context.UserRoles.Find(user.RoleID);
                        var department = user.DepartmentID.HasValue
                            ? context.Departments.Find(user.DepartmentID.Value)
                            : null;

                        CurrentUser = new UserModel
                        {
                            UserID = user.UserID,
                            Username = user.Username,
                            FirstName = user.FirstName,
                            LastName = user.LastName,
                            MiddleName = user.MiddleName,
                            RoleName = role?.RoleName ?? "Пользователь",
                            DepartmentName = department?.DepartmentName ?? "Не указан"
                        };

                        user.LastLoginDate = DateTime.Now;
                        context.SaveChanges();

                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        ShowMessage("Ошибка авторизации",
                            "Неверный логин или пароль",
                            MessageBoxImage.Error);
                        txtPassword.Password = "";
                        txtPassword.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Ошибка подключения",
                    $"Не удалось подключиться к базе данных:\n{ex.Message}",
                    MessageBoxImage.Error);
            }
        }

        private void ShowMessage(string title, string message, MessageBoxImage icon)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void TxtUsername_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateLoginButton();
        }

        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdateLoginButton();
        }

        private void UpdateLoginButton()
        {
            btnLogin.IsEnabled = !string.IsNullOrEmpty(txtUsername.Text) &&
                                !string.IsNullOrEmpty(txtPassword.Password);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && btnLogin.IsEnabled)
            {
                BtnLogin_Click(sender, e);
            }
            else if (e.Key == Key.Escape)
            {
                BtnCancel_Click(sender, e);
            }
        }
    }
}