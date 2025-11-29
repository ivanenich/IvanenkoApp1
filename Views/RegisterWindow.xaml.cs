using System.Windows;
using System.Windows.Input;
using Lope.Data;
using Lope.Models;

namespace Lope.Views
{
    /// <summary>
    /// Окно регистрации нового пользователя
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            fullNameTextBox.Focus();
        }

        /// <summary>
        /// Обработчик кнопки регистрации
        /// </summary>
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // Очистка ошибки
            errorTextBlock.Visibility = Visibility.Collapsed;

            // Валидация ФИО
            string fullName = fullNameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(fullName))
            {
                ShowError("Введите ФИО");
                fullNameTextBox.Focus();
                return;
            }

            // Валидация логина
            string login = loginTextBox.Text.Trim();
            if (string.IsNullOrEmpty(login))
            {
                ShowError("Введите логин");
                loginTextBox.Focus();
                return;
            }

            if (login.Length < 3)
            {
                ShowError("Логин должен содержать минимум 3 символа");
                loginTextBox.Focus();
                return;
            }

            // Валидация пароля
            string password = passwordBox.Password;
            if (string.IsNullOrEmpty(password))
            {
                ShowError("Введите пароль");
                passwordBox.Focus();
                return;
            }

            if (password.Length < 4)
            {
                ShowError("Пароль должен содержать минимум 4 символа");
                passwordBox.Focus();
                return;
            }

            // Проверка подтверждения пароля
            string confirmPassword = confirmPasswordBox.Password;
            if (password != confirmPassword)
            {
                ShowError("Пароли не совпадают");
                confirmPasswordBox.Focus();
                return;
            }

            try
            {
                using var context = new ShoeStoreContext();

                // Проверка уникальности логина
                if (context.Users.Any(u => u.Login == login))
                {
                    ShowError("Пользователь с таким логином уже существует");
                    loginTextBox.Focus();
                    return;
                }

                // Создание нового пользователя
                var newUser = new User
                {
                    Login = login,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                    FullName = fullName,
                    Role = UserRole.Client // Новые пользователи - клиенты
                };

                context.Users.Add(newUser);
                context.SaveChanges();

                MessageBox.Show(
                    $"Регистрация успешна!\n\nДобро пожаловать, {fullName}!\nТеперь вы можете войти в систему.",
                    "Регистрация завершена",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Возврат к окну авторизации
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка регистрации: {ex.Message}");
            }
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
        /// Возврат к окну авторизации
        /// </summary>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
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
    }
}

