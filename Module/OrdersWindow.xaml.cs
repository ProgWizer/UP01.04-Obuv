using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Module
{
    public partial class PickupPoint
    {
        public string Address => string.Join(", ", new[] { PostalCode, City, Street, House }
            .Where(s => !string.IsNullOrWhiteSpace(s)));
    }

    public partial class SalesOrder
    {
        public string Heading => $"Заказ № {SalesOrderID}   •   " + string.Join(", ",
            OrderItem.OrderBy(i => i.Article).Select(i => $"{i.Article} × {i.Quantity}"));
        public string DateLabel => "Дата заказа: " + (OrderDate?.ToString("dd.MM.yyyy") ?? "не указана");
        public Visibility EditVisibility => Core.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
    }

    public partial class OrdersWindow : Window
    {
        public OrdersWindow()
        {
            if (!Core.CanViewOrders) throw new InvalidOperationException("Просмотр доступен менеджеру и администратору.");
            InitializeComponent();
            UserName.Text = Core.CurrentUser.FullName;
            AddOrder.Visibility = Core.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            RefreshOrders();
        }

        internal void RefreshOrders()
        {
            var orders = OrderStore.Load();
            Cards.ItemsSource = orders;
            Summary.Text = "Всего заказов: " + orders.Count;
            if (Core.IsAdmin) Summary.Text += "     •     Нажмите на заказ для редактирования";
        }

        private void Add_Click(object sender, RoutedEventArgs e) => Edit(null);

        private void Edit_Click(object sender, MouseButtonEventArgs e)
        {
            Edit((SalesOrder)((FrameworkElement)sender).DataContext);
        }

        private void Edit(SalesOrder order)
        {
            if (!Core.IsAdmin) return;
            try
            {
                var form = new OrderWindow(order) { Owner = this };
                if (form.ShowDialog() == true) RefreshOrders();
            }
            catch (Exception ex) { Core.Error("Откройте список заново. " + ex.GetBaseException().Message); }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.IsAdmin) return;
            var order = (SalesOrder)((FrameworkElement)sender).DataContext;
            if (MessageBox.Show(this, $"Удалить заказ № {order.SalesOrderID} и все его позиции? Отменить удаление нельзя.",
                "Удаление заказа", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            try
            {
                OrderStore.Delete(order.SalesOrderID);
                RefreshOrders();
                MessageBox.Show(this, "Заказ удалён.", "Заказы", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { Core.Error("Обновите список заказов. " + ex.GetBaseException().Message); }
        }
    }
}
