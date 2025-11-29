using System.Windows;
using System.Windows.Controls;
using Lope.Data;
using Lope.Models;

namespace Lope.Views
{
    /// <summary>
    /// Главное окно приложения - каталог товаров
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Product> allProducts = new();
        private List<Product> filteredProducts = new();
        private List<CartItem> cart = new();
        private bool isInitialized = false;

        /// <summary>
        /// Свойство для биндинга кнопки "В корзину"
        /// </summary>
        public bool CanBuy => App.CurrentUser != null && 
                              App.CurrentUser.Role >= UserRole.Client && 
                              App.CurrentUser.Role != UserRole.Guest;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += MainWindow_Loaded;
        }

        /// <summary>
        /// Обработчик загрузки окна
        /// </summary>
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUserInfo();
            SetupUserInterface();
            LoadCategories();
            LoadProducts();
            isInitialized = true;
        }

        /// <summary>
        /// Загружает информацию о текущем пользователе
        /// </summary>
        private void LoadUserInfo()
        {
            if (App.CurrentUser != null)
            {
                userNameText.Text = App.CurrentUser.FullName;
                userRoleText.Text = $"Роль: {GetRoleDisplayName(App.CurrentUser.Role)}";
            }
        }

        /// <summary>
        /// Настраивает интерфейс в зависимости от роли пользователя
        /// </summary>
        private void SetupUserInterface()
        {
            if (App.CurrentUser == null)
            {
                return;
            }

            var role = App.CurrentUser.Role;

            // Гость - только просмотр товаров
            if (role == UserRole.Guest)
            {
                adminPanel.Visibility = Visibility.Collapsed;
                cartButton.Visibility = Visibility.Collapsed;
            }
            // Клиент - просмотр + корзина
            else if (role == UserRole.Client)
            {
                adminPanel.Visibility = Visibility.Collapsed;
                cartButton.Visibility = Visibility.Visible;
            }
            // Менеджер - управление товарами и заказами
            else if (role == UserRole.Manager)
            {
                adminPanel.Visibility = Visibility.Visible;
                cartButton.Visibility = Visibility.Collapsed;
                manageProductsButton.Visibility = Visibility.Visible;
                ordersButton.Visibility = Visibility.Visible;
                manageUsersButton.Visibility = Visibility.Collapsed;
            }
            // Администратор - полный доступ
            else if (role == UserRole.Admin)
            {
                adminPanel.Visibility = Visibility.Visible;
                cartButton.Visibility = Visibility.Visible;
                manageProductsButton.Visibility = Visibility.Visible;
                ordersButton.Visibility = Visibility.Visible;
                manageUsersButton.Visibility = Visibility.Visible;
            }

            UpdateCartCount();
        }

        /// <summary>
        /// Возвращает отображаемое название роли
        /// </summary>
        private static string GetRoleDisplayName(UserRole role)
        {
            return role switch
            {
                UserRole.Guest => "Гость",
                UserRole.Client => "Клиент",
                UserRole.Manager => "Менеджер",
                UserRole.Admin => "Администратор",
                _ => "Неизвестно"
            };
        }

        /// <summary>
        /// Загружает список категорий для фильтра
        /// </summary>
        private void LoadCategories()
        {
            using var context = new ShoeStoreContext();
            var categories = context.Products
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            categoryComboBox.Items.Clear();
            categoryComboBox.Items.Add(new ComboBoxItem { Content = "Все категории", IsSelected = true });
            
            foreach (var category in categories)
            {
                categoryComboBox.Items.Add(new ComboBoxItem { Content = category });
            }
        }

        /// <summary>
        /// Загружает список товаров из базы данных
        /// </summary>
        private void LoadProducts()
        {
            using var context = new ShoeStoreContext();
            allProducts = context.Products.ToList();
            ApplyFilters();
        }

        /// <summary>
        /// Применяет фильтры и сортировку к списку товаров
        /// </summary>
        private void ApplyFilters()
        {
            if (productsItemsControl == null || statusText == null)
            {
                return;
            }

            filteredProducts = new List<Product>(allProducts);

            // Фильтр по поиску
            string searchText = searchTextBox?.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(searchText))
            {
                filteredProducts = filteredProducts
                    .Where(p => p.Name.ToLower().Contains(searchText) ||
                                p.Description.ToLower().Contains(searchText) ||
                                p.Manufacturer.ToLower().Contains(searchText) ||
                                p.Category.ToLower().Contains(searchText))
                    .ToList();
            }

            // Фильтр по категории
            if (categoryComboBox?.SelectedItem is ComboBoxItem selectedCategory)
            {
                string category = selectedCategory.Content?.ToString() ?? "";
                if (!string.IsNullOrEmpty(category) && category != "Все категории")
                {
                    filteredProducts = filteredProducts
                        .Where(p => p.Category == category)
                        .ToList();
                }
            }

            // Сортировка
            if (sortComboBox?.SelectedIndex >= 0)
            {
                filteredProducts = sortComboBox.SelectedIndex switch
                {
                    0 => filteredProducts.OrderBy(p => p.Name).ToList(),
                    1 => filteredProducts.OrderByDescending(p => p.Name).ToList(),
                    2 => filteredProducts.OrderBy(p => p.DiscountedPrice).ToList(),
                    3 => filteredProducts.OrderByDescending(p => p.DiscountedPrice).ToList(),
                    4 => filteredProducts.OrderByDescending(p => p.Discount).ToList(),
                    _ => filteredProducts
                };
            }

            productsItemsControl.ItemsSource = null;
            productsItemsControl.ItemsSource = filteredProducts;
            UpdateStatusBar();
            UpdateSearchPlaceholder();
        }

        /// <summary>
        /// Обновляет текст статус бара
        /// </summary>
        private void UpdateStatusBar()
        {
            if (statusText == null)
            {
                return;
            }
            
            int totalCount = allProducts.Count;
            int filteredCount = filteredProducts.Count;
            
            if (filteredCount == totalCount)
            {
                statusText.Text = $"Показано товаров: {totalCount}";
            }
            else
            {
                statusText.Text = $"Показано товаров: {filteredCount} из {totalCount}";
            }
        }

        /// <summary>
        /// Обновляет видимость плейсхолдера поиска
        /// </summary>
        private void UpdateSearchPlaceholder()
        {
            if (searchPlaceholder != null)
            {
                searchPlaceholder.Visibility = string.IsNullOrEmpty(searchTextBox?.Text)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Обновляет счетчик корзины
        /// </summary>
        private void UpdateCartCount()
        {
            if (cartCountText != null)
            {
                int count = cart.Sum(c => c.Quantity);
                cartCountText.Text = count.ToString();
            }
        }

        #region Event Handlers

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (isInitialized)
            {
                ApplyFilters();
            }
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isInitialized)
            {
                ApplyFilters();
            }
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isInitialized)
            {
                ApplyFilters();
            }
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            searchTextBox.Text = "";
            categoryComboBox.SelectedIndex = 0;
            sortComboBox.SelectedIndex = 0;
            ApplyFilters();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            cart.Clear();
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        /// <summary>
        /// Добавление товара в корзину
        /// </summary>
        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Product product)
            {
                if (!product.IsInStock)
                {
                    MessageBox.Show("Товар отсутствует на складе!", "Внимание", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var existingItem = cart.FirstOrDefault(c => c.Product.Id == product.Id);
                if (existingItem != null)
                {
                    if (existingItem.Quantity < product.StockQuantity)
                    {
                        existingItem.Quantity++;
                    }
                    else
                    {
                        MessageBox.Show($"Невозможно добавить больше. На складе: {product.StockQuantity} шт.", 
                            "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                else
                {
                    cart.Add(new CartItem { Product = product, Quantity = 1 });
                }

                UpdateCartCount();
                MessageBox.Show($"Товар \"{product.Name}\" добавлен в корзину!", "Успех", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Открытие корзины
        /// </summary>
        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            var cartWindow = new CartWindow(cart);
            cartWindow.Owner = this;
            if (cartWindow.ShowDialog() == true)
            {
                cart.Clear();
                UpdateCartCount();
                LoadProducts(); // Обновляем остатки
            }
        }

        /// <summary>
        /// Вкладка каталога
        /// </summary>
        private void CatalogTab_Click(object sender, RoutedEventArgs e)
        {
            catalogView.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Управление товарами
        /// </summary>
        private void ManageProducts_Click(object sender, RoutedEventArgs e)
        {
            var manageWindow = new ManageProductsWindow();
            manageWindow.Owner = this;
            manageWindow.ShowDialog();
            LoadProducts(); // Обновляем после изменений
            LoadCategories();
        }

        /// <summary>
        /// Просмотр заказов
        /// </summary>
        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            var ordersWindow = new OrdersWindow();
            ordersWindow.Owner = this;
            ordersWindow.ShowDialog();
        }

        /// <summary>
        /// Управление пользователями
        /// </summary>
        private void ManageUsers_Click(object sender, RoutedEventArgs e)
        {
            var usersWindow = new ManageUsersWindow();
            usersWindow.Owner = this;
            usersWindow.ShowDialog();
        }

        #endregion
    }
}
