using System.Windows;
using System.Windows.Input;
using Lope.Data;
using Lope.Models;

namespace Lope.Views
{
    /// <summary>
    /// Окно авторизации пользователя
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            
            // Установка фокуса на поле логина
            loginTextBox.Focus();
        }

        /// <summary>
        /// Обработчик кнопки "Войти"
        /// </summary>
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordBox.Password;

            // Проверка заполнения полей
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Пожалуйста, введите логин и пароль");
                return;
            }

            // Проверка учетных данных
            var user = DatabaseInitializer.ValidateUser(login, password);

            if (user != null)
            {
                // Успешная авторизация
                App.CurrentUser = user;
                OpenMainWindow();
            }
            else
            {
                ShowError("Неверный логин или пароль");
                passwordBox.Clear();
            }
        }

        /// <summary>
        /// Обработчик кнопки "Войти как гость"
        /// </summary>
        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = DatabaseInitializer.CreateGuestUser();
            OpenMainWindow();
        }

        /// <summary>
        /// Открывает главное окно и закрывает окно авторизации
        /// </summary>
        private void OpenMainWindow()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        /// <summary>
        /// Отображает сообщение об ошибке
        /// </summary>
        private void ShowError(string message)
        {
            errorTextBlock.Text = message;
            errorTextBlock.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Обработчик закрытия окна
        /// </summary>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        /// <summary>
        /// Обработчик перетаскивания окна
        /// </summary>
        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        /// <summary>
        /// Обработчик кнопки регистрации
        /// </summary>
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
        }
    }
}

