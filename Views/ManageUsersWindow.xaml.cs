using System.Windows;
using Lope.Data;
using Lope.Models;

namespace Lope.Views
{
    /// <summary>
    /// Окно управления пользователями (только для администратора)
    /// </summary>
    public partial class ManageUsersWindow : Window
    {
        public ManageUsersWindow()
        {
            InitializeComponent();
            LoadUserInfo();
            LoadUsers();
        }

        private void LoadUserInfo()
        {
            if (App.CurrentUser != null)
            {
                userInfoText.Text = $"Администратор: {App.CurrentUser.FullName}";
            }
        }

        private void LoadUsers()
        {
            using var context = new ShoeStoreContext();
            usersDataGrid.ItemsSource = context.Users.OrderBy(u => u.Login).ToList();
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EditUserWindow(null);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadUsers();
            }
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            if (usersDataGrid.SelectedItem is User user)
            {
                var editWindow = new EditUserWindow(user);
                editWindow.Owner = this;
                if (editWindow.ShowDialog() == true)
                {
                    LoadUsers();
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (usersDataGrid.SelectedItem is User user)
            {
                if (user.Id == App.CurrentUser?.Id)
                {
                    MessageBox.Show("Нельзя удалить собственную учетную запись!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = MessageBox.Show(
                    $"Удалить пользователя \"{user.Login}\" ({user.FullName})?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using var context = new ShoeStoreContext();
                        var userToDelete = context.Users.Find(user.Id);
                        if (userToDelete != null)
                        {
                            context.Users.Remove(userToDelete);
                            context.SaveChanges();
                            LoadUsers();
                            MessageBox.Show("Пользователь удален", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}

