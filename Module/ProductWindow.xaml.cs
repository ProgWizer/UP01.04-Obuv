using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Module
{
    public class SizeRow
    {
        public string Size { get; set; }
        public string Quantity { get; set; }
    }

    public partial class ProductWindow : Window
    {
        private readonly Product item;
        internal readonly ObservableCollection<SizeRow> Rows = new ObservableCollection<SizeRow>();
        private BitmapSource replacement;

        public ProductWindow(Product product)
        {
            if (!Core.IsAdmin) throw new InvalidOperationException("Изменения доступны администратору.");
            InitializeComponent();
            bool adding = product == null;
            item = adding ? new Product() : Core.DB.Product.AsNoTracking().Include(p => p.Stock)
                .Include(p => p.ProductType).Single(p => p.Article == product.Article);
            Title = adding ? "Добавление товара" : "Редактирование товара";
            IdArea.Visibility = adding ? Visibility.Collapsed : Visibility.Visible;
            IdBox.Text = item.ProductID.ToString();
            Article.Text = item.Article;
            Article.IsReadOnly = !adding;
            Article.MaxLength = 20;
            TitleBox.ItemsSource = Core.DB.ProductType.AsNoTracking().OrderBy(t => t.Name).ToList();
            TitleBox.Text = item.ProductType?.Name ?? "";
            CategoryBox.ItemsSource = Core.DB.Category.AsNoTracking().OrderBy(c => c.Name).ToList();
            CategoryBox.SelectedValuePath = "CategoryID";
            Maker.ItemsSource = Core.DB.Manufacturer.AsNoTracking().OrderBy(m => m.Name).ToList();
            Maker.SelectedValuePath = "ManufacturerID";
            SupplierBox.ItemsSource = Core.DB.Supplier.AsNoTracking().OrderBy(s => s.Name).ToList();
            SupplierBox.SelectedValuePath = "SupplierID";
            UnitBox.ItemsSource = Core.DB.Unit.AsNoTracking().OrderBy(u => u.Name).ToList();
            UnitBox.SelectedValuePath = "UnitID";
            if (adding) UnitBox.SelectedIndex = 0;
            else
            {
                CategoryBox.SelectedValue = item.CategoryID;
                Maker.SelectedValue = item.ManufacturerID;
                SupplierBox.SelectedValue = item.SupplierID;
                UnitBox.SelectedValue = item.UnitID;
            }
            Price.Text = item.Price.ToString("F2");
            Discount.Text = item.Discount.ToString();
            Description.Text = item.Description;
            Preview.Source = Core.Photo(item.Photo);
            foreach (var s in item.Stock.OrderBy(s => s.ShoeSize))
                Rows.Add(new SizeRow { Size = s.ShoeSize.ToString(), Quantity = s.Quantity.ToString() });
            Sizes.ItemsSource = Rows;
        }

        internal void ChoosePhoto(string path)
        {
            var image = Core.ReadImage(path);
            double scale = Math.Min(1, Math.Min(300.0 / image.PixelWidth, 200.0 / image.PixelHeight));
            replacement = new TransformedBitmap(image, new ScaleTransform(scale, scale));
            Preview.Source = replacement;
        }

        private void Photo_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Фотографии|*.png;*.jpg;*.jpeg;*.bmp" };
            if (dialog.ShowDialog(this) != true) return;
            try { ChoosePhoto(dialog.FileName); }
            catch (Exception) { Core.Error("Выберите исправный файл PNG, JPEG или BMP."); }
        }

        internal void Save()
        {
            Sizes.CommitEdit(System.Windows.Controls.DataGridEditingUnit.Cell, true);
            Sizes.CommitEdit(System.Windows.Controls.DataGridEditingUnit.Row, true);
            if (string.IsNullOrWhiteSpace(Article.Text) || string.IsNullOrWhiteSpace(Description.Text)
                || string.IsNullOrWhiteSpace(TitleBox.Text) || TitleBox.Text.Trim().Length > 100)
                throw new InvalidOperationException("Укажите артикул, название до 100 символов и описание.");
            if (CategoryBox.SelectedItem == null || Maker.SelectedItem == null || SupplierBox.SelectedItem == null || UnitBox.SelectedItem == null)
                throw new InvalidOperationException("Выберите категорию, производителя, поставщика и единицу измерения.");
            decimal price;
            byte discount;
            if (!decimal.TryParse(Price.Text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price)
                || price > 9999999999.99m || decimal.Round(price, 2) != price)
                throw new InvalidOperationException("Введите цену от 0 до 9 999 999 999,99 с точностью до копеек.");
            if (!byte.TryParse(Discount.Text, out discount) || discount > 100)
                throw new InvalidOperationException("Скидка должна быть целым числом от 0 до 100.");
            var stock = new System.Collections.Generic.Dictionary<byte,int>();
            foreach (var row in Rows)
            {
                byte size;
                int quantity;
                if (!byte.TryParse(row.Size, out size) || size == 0 || !int.TryParse(row.Quantity, out quantity) || quantity < 0)
                    throw new InvalidOperationException("Укажите размер от 1 до 255 и целое количество от 0 в каждой строке.");
                if (stock.ContainsKey(size)) throw new InvalidOperationException("Объедините строки размера " + size + ".");
                stock.Add(size, quantity);
            }
            if (stock.Count == 0) throw new InvalidOperationException("Введите хотя бы один размер и количество.");
            item.Article = Article.Text.Trim();
            item.CategoryID = (int)CategoryBox.SelectedValue;
            item.ManufacturerID = (int)Maker.SelectedValue;
            item.SupplierID = (int)SupplierBox.SelectedValue;
            item.UnitID = (int)UnitBox.SelectedValue;
            item.Price = price;
            item.Discount = discount;
            item.Description = Description.Text.Trim();
            ProductStore.Save(item, TitleBox.Text.Trim(), stock, replacement);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try { Save(); }
            catch (Exception ex)
            {
                Core.Error(ex.GetBaseException().Message + " Проверьте поля и доступ к базе и папке Images.");
                return;
            }
            MessageBox.Show("Товар сохранён.", "Каталог", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }
    }
}
