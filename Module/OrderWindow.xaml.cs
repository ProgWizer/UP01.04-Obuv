using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Module
{
    internal class OrderChoice
    {
        public string Article { get; set; }
        public string Label { get; set; }
    }

    internal class OrderLine
    {
        public List<OrderChoice> Choices { get; set; }
        public string Article { get; set; }
        public string Quantity { get; set; }
    }

    public partial class OrderWindow : Window
    {
        private readonly int id;
        private readonly List<OrderChoice> choices;
        internal readonly ObservableCollection<OrderLine> Lines = new ObservableCollection<OrderLine>();

        public OrderWindow(SalesOrder order)
        {
            if (!Core.IsAdmin) throw new InvalidOperationException("Изменения доступны администратору.");
            InitializeComponent();
            id = order?.SalesOrderID ?? 0;
            Title = order == null ? "Добавление заказа" : $"Редактирование заказа № {id}";
            Status.ItemsSource = Core.DB.OrderStatus.OrderBy(s => s.Name).ToList();
            Point.ItemsSource = Core.DB.PickupPoint.OrderBy(p => p.Street).ToList();
            Customer.ItemsSource = Core.DB.AppUser.OrderBy(u => u.FullName)
                .Select(u => new { u.AppUserID, Title = u.FullName + " · " + u.LoginName }).ToList();
            choices = Core.DB.Product.OrderBy(p => p.Article).Select(p => new OrderChoice
            {
                Article = p.Article,
                Label = p.Article + "   —   " + p.ProductType.Name + " · " + p.Manufacturer.Name
            }).ToList();
            Items.ItemsSource = Lines;
            if (order == null)
            {
                Status.SelectedValue = 2;
                Ordered.SelectedDate = DateTime.Today;
                AddLine();
            }
            else
            {
                Customer.SelectedValue = order.AppUserID;
                Status.SelectedValue = order.OrderStatusID;
                Point.SelectedValue = order.PickupPointID;
                Ordered.SelectedDate = order.OrderDate;
                Delivery.SelectedDate = order.DeliveryDate;
                Code.Text = order.PickupCode;
                if (!order.OrderDate.HasValue)
                    Note.Text = order.ImportNote + ". Уточните дату или оставьте поле пустым.";
                foreach (var line in order.OrderItem.OrderBy(i => i.Article)) AddLine(line.Article, line.Quantity);
            }
        }

        internal void AddLine(string article = null, int quantity = 1)
        {
            Lines.Add(new OrderLine { Choices = choices, Article = article, Quantity = quantity.ToString() });
        }

        private void AddLine_Click(object sender, RoutedEventArgs e) => AddLine();

        private void RemoveLine_Click(object sender, RoutedEventArgs e)
        {
            Lines.Remove((OrderLine)((FrameworkElement)sender).DataContext);
        }

        private void DateError(object sender, DatePickerDateValidationErrorEventArgs e)
        {
            e.ThrowException = false;
            Core.Error("Укажите существующую дату в формате ДД.ММ.ГГГГ или выберите её в календаре.");
        }

        internal void Save()
        {
            if (Customer.SelectedValue == null || Point.SelectedValue == null || Status.SelectedValue == null)
                throw new InvalidOperationException("Выберите покупателя, статус и пункт выдачи.");
            if (string.IsNullOrWhiteSpace(Code.Text)) throw new InvalidOperationException("Введите код получения.");
            if (!Delivery.SelectedDate.HasValue) throw new InvalidOperationException("Выберите дату выдачи.");
            var lines = new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in Lines)
            {
                int count;
                if (string.IsNullOrWhiteSpace(row.Article) || !int.TryParse(row.Quantity, out count) || count < 1)
                    throw new InvalidOperationException("Выберите артикул и укажите целое количество от 1 для каждой позиции.");
                if (lines.ContainsKey(row.Article))
                    throw new InvalidOperationException("Артикул " + row.Article + " повторяется. Объедините позиции.");
                lines.Add(row.Article, count);
            }
            var input = new SalesOrder
            {
                SalesOrderID = id,
                AppUserID = (int)Customer.SelectedValue,
                OrderStatusID = (int)Status.SelectedValue,
                PickupPointID = (int)Point.SelectedValue,
                PickupCode = Code.Text.Trim(),
                OrderDate = Ordered.SelectedDate,
                DeliveryDate = Delivery.SelectedDate.Value
            };
            OrderStore.Save(input, lines);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try { Save(); }
            catch (Exception ex)
            {
                Core.Error("Заказ не сохранён. " + ex.GetBaseException().Message);
                return;
            }
            MessageBox.Show(this, "Заказ сохранён.", "Заказы", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }
    }
}
