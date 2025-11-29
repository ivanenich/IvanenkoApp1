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
            InitializeDateFilters();
            LoadOrders();
        }

        private void LoadUserInfo()
        {
            if (App.CurrentUser != null)
            {
                userInfoText.Text = $"Пользователь: {App.CurrentUser.FullName}";
            }
        }

        private void InitializeDateFilters()
        {
            // Устанавливаем начальную дату - месяц назад
            startDatePicker.SelectedDate = DateTime.Now.AddMonths(-1);
            // Устанавливаем конечную дату - сегодня
            endDatePicker.SelectedDate = DateTime.Now;
        }

        private void LoadOrders()
        {
            using var context = new ShoeStoreContext();
            var query = context.Orders
                .Include(o => o.User)
                .Include(o => o.PickupPoint)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .AsQueryable();

            // Фильтрация по дате
            if (startDatePicker.SelectedDate.HasValue)
            {
                var startDate = startDatePicker.SelectedDate.Value.Date;
                query = query.Where(o => o.OrderDate >= startDate);
            }

            if (endDatePicker.SelectedDate.HasValue)
            {
                var endDate = endDatePicker.SelectedDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(o => o.OrderDate <= endDate);
            }

            var orders = query
                .OrderByDescending(o => o.OrderDate)
                .ToList();
            
            ordersDataGrid.ItemsSource = orders;
            UpdateStatistics(orders);
        }

        private void UpdateStatistics(List<Order> orders)
        {
            // Исключаем отмененные заказы из статистики
            var validOrders = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();

            // Общая выручка
            decimal totalRevenue = validOrders.Sum(o => o.TotalAmount);
            totalRevenueText.Text = $"{totalRevenue:N2} ₽";

            // Количество заказов
            int ordersCount = validOrders.Count;
            ordersCountText.Text = ordersCount.ToString();

            // Средний чек
            decimal averageCheck = ordersCount > 0 ? totalRevenue / ordersCount : 0;
            averageCheckText.Text = $"{averageCheck:N2} ₽";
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

        private void DateFilter_Changed(object? sender, RoutedEventArgs e)
        {
            if (startDatePicker.SelectedDate.HasValue && endDatePicker.SelectedDate.HasValue)
            {
                if (startDatePicker.SelectedDate.Value > endDatePicker.SelectedDate.Value)
                {
                    MessageBox.Show("Начальная дата не может быть больше конечной!", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            LoadOrders();
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            startDatePicker.SelectedDate = DateTime.Now.AddMonths(-1);
            endDatePicker.SelectedDate = DateTime.Now;
            LoadOrders();
        }
    }
}

