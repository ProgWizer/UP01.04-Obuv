using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Module
{
    internal static class Core
    {
        public static Obuv_M3Entities DB = new Obuv_M3Entities();
        public static AppUser CurrentUser;
        public static bool IsAdmin => CurrentUser?.UserRoleID == 1;
        public static bool CanSearch => IsAdmin || CurrentUser?.UserRoleID == 2;
        public static bool CanViewOrders => IsAdmin || CurrentUser?.UserRoleID == 2;
        public static readonly string Images = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        public static bool SignIn(string login, string password)
        {
            var user = DB.AppUser.AsNoTracking().Include(u => u.UserRole)
                .FirstOrDefault(u => u.LoginName == login);
            CurrentUser = user != null && user.UserPassword == password ? user : null;
            return CurrentUser != null;
        }

        public static void Reset()
        {
            DB.Dispose();
            DB = new Obuv_M3Entities();
        }

        public static void Error(string text)
        {
            MessageBox.Show(text, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static BitmapSource Photo(string name)
        {
            foreach (var file in new[] { name, "picture.png" })
            {
                if (string.IsNullOrEmpty(file)) continue;
                try
                {
                    string path = Path.Combine(Images, Path.GetFileName(file));
                    if (File.Exists(path)) return ReadImage(path);
                }
                catch (Exception) { continue; }
            }
            return null;
        }

        public static BitmapSource ReadImage(string path)
        {
            // OnLoad освобождает файл до замены снимка в открытом каталоге.
            var image = new BitmapImage();
            using (var stream = File.OpenRead(path))
            {
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = stream;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }
    }

    public partial class Product
    {
        public long Total => Stock.Sum(s => (long)s.Quantity);
        public decimal FinalPrice => Price * (100 - Discount) / 100;
        public BitmapSource Picture => Core.Photo(Photo);
        public string RowColor => Total == 0 ? "LightBlue" : Discount > 15 ? "#2E8B57" : "White";
        public Visibility OldPrice => Discount > 0 ? Visibility.Visible : Visibility.Collapsed;
        public Visibility AdminButtons => Core.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        public string SearchText => string.Join(" ", Article, ProductType.Name, Category.Name,
            Description, Manufacturer.Name, Supplier.Name, Unit.Name, Photo);
    }
}

