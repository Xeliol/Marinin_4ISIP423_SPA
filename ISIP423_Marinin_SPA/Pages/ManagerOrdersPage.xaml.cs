using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP423_Marinin_SPA.Pages
{
    public partial class ManagerOrdersPage : Page
    {
        public ManagerOrdersPage()
        {
            InitializeComponent();
            this.IsVisibleChanged += Page_IsVisibleChanged;
            LoadOrders();
        }

        private void LoadOrders()
        {
            Core.Context.ChangeTracker.Entries().ToList().ForEach(x => x.Reload());

            var orders = Core.Context.Orders
                .Include(o => o.Users)
                .Include(o => o.PaymentTypes)
                .Include(o => o.ProductsOrder.Select(po => po.Products))
                .OrderBy(o => o.Delivered)               // сначала недоставленные
                .ThenByDescending(o => o.PreferedDate)   // затем самые свежие
                .ToList();

            OrdersItemsControl.ItemsSource = orders;

            int delivered = orders.Count(o => o.Delivered);
            TbPendingCount.Text = (orders.Count - delivered).ToString();
            TbDeliveredCount.Text = delivered.ToString();
        }

        private void MarkDelivered_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button btn) || !(btn.DataContext is Orders order))
                return;

            if (order.Delivered) return;

            string clientName = order.Users?.Name ?? "клиента";
            string action = order.IsPickup ? "выдан клиенту" : "доставлен";
            if (MessageBox.Show(
                    $"Отметить заказ №{order.OrderID} ({clientName}) как {action}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question)
                != MessageBoxResult.Yes)
                return;

            try
            {
                order.Delivered = true;
                Core.Context.SaveChanges();
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                    "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
                LoadOrders();
        }
    }
}