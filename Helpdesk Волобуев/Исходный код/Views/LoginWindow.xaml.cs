using System;
using System.Data.SqlClient;
using System.Windows;
using HelpDesk.Helpers;
using HelpDesk.Services;

namespace HelpDesk.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _auth = new AuthService();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordInput.Password;

            if (String.IsNullOrWhiteSpace(login) || String.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "HelpDesk",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var user = _auth.Authenticate(login, password);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "HelpDesk",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                UserSession.CurrentUser = user;
                new MainWindow().Show();
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Не удалось подключиться к базе HelpDesk. Проверьте SQL Server и имя базы.\n\n" + ex.Message,
                    "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка входа: " + ex.Message, "HelpDesk",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
