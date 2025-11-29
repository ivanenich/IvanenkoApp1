using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Lope.Data;
using Lope.Models;

namespace Lope.Views
{
    /// <summary>
    /// Окно просмотра и управления заказами
    /// </summary>
    public partial class OrdersWindow : Window
    {
        public OrdersWindow()
        {
            InitializeComponent();
            LoadUserInfo();
            LoadOrders();
        }

        private void LoadUserInfo()
        {
            if (App.CurrentUser != null)
            {
                userInfoText.Text = $"Пользователь: {App.CurrentUser.FullName}";
            }
        }

        private void LoadOrders()
        {
            using var context = new ShoeStoreContext();
            var orders = context.Orders
                .Include(o => o.User)
                .Include(o => o.PickupPoint)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
            
            ordersDataGrid.ItemsSource = orders;
        }

        private void OrdersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ordersDataGrid.SelectedItem is Order order)
            {
                orderItemsControl.ItemsSource = order.Items;
                noOrderSelectedText.Visibility = Visibility.Collapsed;
            }
            else
            {
                orderItemsControl.ItemsSource = null;
                noOrderSelectedText.Visibility = Visibility.Visible;
            }
        }

        private void UpdateOrderStatus(Order order, OrderStatus newStatus)
        {
            try
            {
                using var context = new ShoeStoreContext();
                var orderToUpdate = context.Orders.Find(order.Id);
                if (orderToUpdate != null)
                {
                    orderToUpdate.Status = newStatus;
                    context.SaveChanges();
                    LoadOrders();
                    MessageBox.Show($"Статус заказа №{order.Id} изменен на \"{GetStatusName(newStatus)}\"",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetStatusName(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "Ожидает обработки",
                OrderStatus.Confirmed => "Подтвержден",
                OrderStatus.Shipped => "Отправлен",
                OrderStatus.Delivered => "Доставлен",
                OrderStatus.Cancelled => "Отменен",
                _ => "Неизвестно"
            };
        }

        private void ConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                if (order.Status == OrderStatus.Pending)
                {
                    UpdateOrderStatus(order, OrderStatus.Confirmed);
                }
                else
                {
                    MessageBox.Show("Можно подтвердить только заказ в статусе 'Ожидает обработки'",
                        "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void ShipOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                if (order.Status == OrderStatus.Confirmed)
                {
                    UpdateOrderStatus(order, OrderStatus.Shipped);
                }
                else
                {
                    MessageBox.Show("Можно отправить только подтвержденный заказ",
                        "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                if (order.Status == OrderStatus.Cancelled)
                {
                    MessageBox.Show("Заказ уже отменен",
                        "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (order.Status == OrderStatus.Shipped || order.Status == OrderStatus.Delivered)
                {
                    MessageBox.Show("Нельзя отменить отправленный или доставленный заказ",
                        "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Отменить заказ №{order.Id}?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using var context = new ShoeStoreContext();
                        var orderToCancel = context.Orders
                            .Include(o => o.Items)
                            .FirstOrDefault(o => o.Id == order.Id);

                        if (orderToCancel != null)
                        {
                            // Возвращаем товары на склад
                            foreach (var item in orderToCancel.Items)
                            {
                                var product = context.Products.Find(item.ProductId);
                                if (product != null)
                                {
                                    product.StockQuantity += item.Quantity;
                                }
                            }

                            orderToCancel.Status = OrderStatus.Cancelled;
                            context.SaveChanges();
                            LoadOrders();
                            MessageBox.Show($"Заказ №{order.Id} отменен. Товары возвращены на склад.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}

