using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Module
{
    public partial class CatalogWindow : Window
    {
        private List<Product> products;

        public CatalogWindow()
        {
            InitializeComponent();
            Orders.Visibility = Core.CanViewOrders ? Visibility.Visible : Visibility.Collapsed;
            FullName.Text = Core.CurrentUser?.FullName ?? "Гость";
            Role.Text = Core.CurrentUser?.UserRole.Name.Replace("Авторизированный", "Авторизованный") ?? "Просмотр каталога";
            Filters.Visibility = Core.CanSearch ? Visibility.Visible : Visibility.Collapsed;
            Add.Visibility = Core.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            Suppliers.Items.Add("Все поставщики");
            foreach (var name in Core.DB.Supplier.OrderBy(s => s.Name).Select(s => s.Name))
                Suppliers.Items.Add(name);
            Suppliers.SelectedIndex = 0;
            RefreshProducts();
        }

        internal void RefreshProducts()
        {
            products = Core.DB.Product.AsNoTracking().Include(p => p.Category)
                .Include(p => p.Supplier).Include(p => p.ProductType).Include(p => p.Manufacturer)
                .Include(p => p.Stock).Include(p => p.Unit)
                .OrderBy(p => p.Photo == null).ThenBy(p => p.ProductID).ToList();
            ApplyFilters();
        }

        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            if (products != null) ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<Product> rows = products;
            if (Core.CanSearch)
            {
                var words = Search.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                rows = rows.Where(p => words.All(w => p.SearchText.IndexOf(w, StringComparison.CurrentCultureIgnoreCase) >= 0));
                if (Suppliers.SelectedIndex > 0) rows = rows.Where(p => p.Supplier.Name == (string)Suppliers.SelectedItem);
                if (Sort.SelectedIndex == 1) rows = rows.OrderBy(p => p.Total);
                if (Sort.SelectedIndex == 2) rows = rows.OrderByDescending(p => p.Total);
            }
            var result = rows.ToList();
            Cards.ItemsSource = result;
            Count.Text = result.Count == 0 ? "Товары не найдены" : $"Показано товаров: {result.Count} из {products.Count}";
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.CanViewOrders) return;
            try
            {
                var orders = new OrdersWindow { Owner = this };
                orders.ShowDialog();
            }
            catch (Exception ex) { Core.Error("Проверьте подключение к базе. " + ex.GetBaseException().Message); }
        }

        private void Back_Click(object sender, RoutedEventArgs e) => Close();
        private void Add_Click(object sender, RoutedEventArgs e) => Edit(null);
        private void Edit_Click(object sender, MouseButtonEventArgs e) => Edit((Product)((FrameworkElement)sender).DataContext);

        private void Edit(Product product)
        {
            if (!Core.IsAdmin) return;
            try
            {
                var editor = new ProductWindow(product) { Owner = this };
                if (editor.ShowDialog() == true) RefreshProducts();
            }
            catch (Exception ex) { Core.Error("Проверьте соединение и откройте каталог снова. " + ex.GetBaseException().Message); }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.IsAdmin) return;
            var product = (Product)((FrameworkElement)sender).DataContext;
            try
            {
                if (Core.DB.OrderItem.Any(i => i.Article == product.Article))
                {
                    MessageBox.Show("Товар входит в заказ. Удаление запрещено. Можно изменить остатки.", "Товар в заказе", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (MessageBox.Show($"Удалить {product.Article}, его остатки и фото? Отменить удаление нельзя.",
                    "Удаление товара", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;
                ProductStore.Delete(product);
                RefreshProducts();
                MessageBox.Show("Товар удалён.", "Каталог", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { Core.Error("Обновите каталог и проверьте связь с заказами. " + ex.GetBaseException().Message); }
        }
    }
}

