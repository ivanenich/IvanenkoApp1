using System.Windows;
using Lope.Data;
using Lope.Models;

namespace Lope.Views
{
    /// <summary>
    /// Окно управления товарами (для менеджера/админа)
    /// </summary>
    public partial class ManageProductsWindow : Window
    {
        public ManageProductsWindow()
        {
            InitializeComponent();
            LoadUserInfo();
            LoadProducts();
        }

        private void LoadUserInfo()
        {
            if (App.CurrentUser != null)
            {
                userInfoText.Text = $"Пользователь: {App.CurrentUser.FullName}";
            }
        }

        private void LoadProducts()
        {
            using var context = new ShoeStoreContext();
            productsDataGrid.ItemsSource = context.Products.OrderBy(p => p.Name).ToList();
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EditProductWindow(null);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (productsDataGrid.SelectedItem is Product product)
            {
                var editWindow = new EditProductWindow(product);
                editWindow.Owner = this;
                if (editWindow.ShowDialog() == true)
                {
                    LoadProducts();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (productsDataGrid.SelectedItem is Product product)
            {
                var result = MessageBox.Show(
                    $"Удалить товар \"{product.Name}\"?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using var context = new ShoeStoreContext();
                        var productToDelete = context.Products.Find(product.Id);
                        if (productToDelete != null)
                        {
                            context.Products.Remove(productToDelete);
                            context.SaveChanges();
                            LoadProducts();
                            MessageBox.Show("Товар удален", "Успех",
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
                MessageBox.Show("Выберите товар для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}

