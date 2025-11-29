using System.Windows;
using System.Windows.Controls;
using Lope.Data;
using Lope.Models;

namespace Lope.Views
{
    /// <summary>
    /// Окно редактирования/добавления пользователя
    /// </summary>
    public partial class EditUserWindow : Window
    {
        private User? existingUser;

        public EditUserWindow(User? user)
        {
            InitializeComponent();
            existingUser = user;

            if (user != null)
            {
                titleText.Text = "Редактирование пользователя";
                Title = "Редактирование пользователя";
                passwordLabel.Text = "Новый пароль (оставьте пустым, чтобы не менять)";
                LoadUserData(user);
            }
            else
            {
                titleText.Text = "Новый пользователь";
                Title = "Добавление пользователя";
            }
        }

        private void LoadUserData(User user)
        {
            loginTextBox.Text = user.Login;
            fullNameTextBox.Text = user.FullName;
            
            // Выбираем роль
            foreach (ComboBoxItem item in roleComboBox.Items)
            {
                if (item.Tag?.ToString() == ((int)user.Role).ToString())
                {
                    roleComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(loginTextBox.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                loginTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(fullNameTextBox.Text))
            {
                MessageBox.Show("Введите ФИО", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                fullNameTextBox.Focus();
                return;
            }

            // Для нового пользователя пароль обязателен
            if (existingUser == null && string.IsNullOrWhiteSpace(passwordBox.Password))
            {
                MessageBox.Show("Введите пароль", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                passwordBox.Focus();
                return;
            }

            if (roleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var context = new ShoeStoreContext();

                // Проверка уникальности логина
                var existingLogin = context.Users.FirstOrDefault(u => 
                    u.Login == loginTextBox.Text.Trim() && 
                    (existingUser == null || u.Id != existingUser.Id));
                
                if (existingLogin != null)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    loginTextBox.Focus();
                    return;
                }

                User user;
                if (existingUser != null)
                {
                    user = context.Users.Find(existingUser.Id)!;
                }
                else
                {
                    user = new User();
                    context.Users.Add(user);
                }

                user.Login = loginTextBox.Text.Trim();
                user.FullName = fullNameTextBox.Text.Trim();
                
                // Обновляем пароль, только если он указан
                if (!string.IsNullOrWhiteSpace(passwordBox.Password))
                {
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(passwordBox.Password);
                }

                // Получаем роль
                var selectedRole = (ComboBoxItem)roleComboBox.SelectedItem;
                user.Role = (UserRole)int.Parse(selectedRole.Tag.ToString()!);

                context.SaveChanges();

                MessageBox.Show(existingUser != null ? "Пользователь обновлен" : "Пользователь добавлен",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

