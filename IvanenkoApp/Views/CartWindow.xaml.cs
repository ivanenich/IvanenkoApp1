using System.Windows;
using System.Windows.Controls;
using Lope.Data;
using Lope.Models;

namespace Lope.Views
{
    /// <summary>
    /// Окно корзины покупок
    /// </summary>
    public partial class CartWindow : Window
    {
        private List<CartItem> cart;

        public CartWindow(List<CartItem> cartItems)
        {
            InitializeComponent();
            cart = cartItems;
            LoadPickupPoints();
            RefreshCart();
        }

        /// <summary>
        /// Загружает список пунктов выдачи
        /// </summary>
        private void LoadPickupPoints()
        {
            using var context = new ShoeStoreContext();
            var pickupPoints = context.PickupPoints
                .OrderBy(p => p.Street)
                .ThenBy(p => p.HouseNumber)
                .ToList();
            
            pickupPointComboBox.ItemsSource = pickupPoints;
            if (pickupPoints.Any())
            {
                pickupPointComboBox.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Обновляет отображение корзины
        /// </summary>
        private void RefreshCart()
        {
            cartListView.ItemsSource = null;
            cartListView.ItemsSource = cart;

            bool hasItems = cart.Any();
            cartListView.Visibility = hasItems ? Visibility.Visible : Visibility.Collapsed;
            emptyCartText.Visibility = hasItems ? Visibility.Collapsed : Visibility.Visible;
            checkoutButton.IsEnabled = hasItems;

            UpdateTotal();
        }

        /// <summary>
        /// Обновляет итоговую сумму
        /// </summary>
        private void UpdateTotal()
        {
            decimal total = cart.Sum(c => c.TotalPrice);
            totalAmountText.Text = $"{total:N2} ₽";
        }

        /// <summary>
        /// Увеличить количество
        /// </summary>
        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CartItem item)
            {
                if (item.Quantity < item.Product.StockQuantity)
                {
                    item.Quantity++;
                    RefreshCart();
                }
                else
                {
                    MessageBox.Show($"На складе только {item.Product.StockQuantity} шт.", 
                        "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        /// <summary>
        /// Уменьшить количество
        /// </summary>
        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CartItem item)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    cart.Remove(item);
                }
                RefreshCart();
            }
        }

        /// <summary>
        /// Удалить товар из корзины
        /// </summary>
        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CartItem item)
            {
                cart.Remove(item);
                RefreshCart();
            }
        }

        /// <summary>
        /// Продолжить покупки
        /// </summary>
        private void ContinueShopping_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        /// <summary>
        /// Оформить заказ
        /// </summary>
        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (!cart.Any())
            {
                MessageBox.Show("Корзина пуста!", "Внимание", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (pickupPointComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите пункт выдачи!", "Внимание", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedPickupPoint = (PickupPoint)pickupPointComboBox.SelectedItem;

            var result = MessageBox.Show(
                $"Оформить заказ на сумму {totalAmountText.Text}?\n\nПункт выдачи:\n{selectedPickupPoint.FullAddress}",
                "Подтверждение заказа",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using var context = new ShoeStoreContext();

                    // Создаем заказ
                    var order = new Order
                    {
                        UserId = App.CurrentUser!.Id,
                        OrderDate = DateTime.Now,
                        Status = OrderStatus.Pending,
                        TotalAmount = cart.Sum(c => c.TotalPrice),
                        PickupPointCode = selectedPickupPoint.Code
                    };

                    context.Orders.Add(order);
                    context.SaveChanges();

                    // Добавляем позиции заказа и обновляем остатки
                    foreach (var cartItem in cart)
                    {
                        var orderItem = new OrderItem
                        {
                            OrderId = order.Id,
                            ProductId = cartItem.Product.Id,
                            Quantity = cartItem.Quantity,
                            UnitPrice = cartItem.Product.Price,
                            AppliedDiscount = cartItem.Product.Discount
                        };

                        context.OrderItems.Add(orderItem);

                        // Уменьшаем остаток на складе
                        var product = context.Products.Find(cartItem.Product.Id);
                        if (product != null)
                        {
                            product.StockQuantity -= cartItem.Quantity;
                        }
                    }

                    context.SaveChanges();

                    MessageBox.Show(
                        $"Заказ №{order.Id} успешно оформлен!\n\nСумма: {totalAmountText.Text}\n\nПункт выдачи:\n{selectedPickupPoint.FullAddress}",
                        "Заказ оформлен",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    DialogResult = true;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Ошибка при оформлении заказа: {ex.Message}",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }
    }
}
