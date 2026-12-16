using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;

namespace Module
{
    internal static class ProductStore
    {
        public static void Save(Product input, string name, Dictionary<byte,int> stock, BitmapSource photo)
        {
            if (!Core.IsAdmin) throw new InvalidOperationException("Войдите как администратор.");
            string oldPhoto = null;
            string newPath = null;
            try
            {
                using (var transaction = Core.DB.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    var p = Core.DB.Product.Include(x => x.Stock).SingleOrDefault(x => x.Article == input.Article);
                    if (input.ProductID == 0)
                    {
                        if (p != null) throw new InvalidOperationException("Артикул уже существует. Выберите другой.");
                        p = new Product { Article = input.Article };
                        p.ProductID = (Core.DB.Product.Max(x => (int?)x.ProductID) ?? 0) + 1;
                        Core.DB.Product.Add(p);
                    }
                    else if (p == null || p.ProductID != input.ProductID)
                        throw new InvalidOperationException("Карточка устарела. Войдите в каталог заново.");

                    var type = Core.DB.ProductType.FirstOrDefault(t => t.Name == name);
                    if (type == null)
                    {
                        type = new ProductType { Name = name };
                        type.ProductTypeID = (Core.DB.ProductType.Max(t => (int?)t.ProductTypeID) ?? 0) + 1;
                        Core.DB.ProductType.Add(type);
                    }
                    p.ProductType = type;
                    p.ProductTypeID = type.ProductTypeID;
                    p.CategoryID = input.CategoryID;
                    p.SupplierID = input.SupplierID;
                    p.UnitID = input.UnitID;
                    p.ManufacturerID = input.ManufacturerID;
                    p.Description = input.Description;
                    p.Price = input.Price;
                    p.Discount = input.Discount;
                    // Размерный ряд модели может быть шире доступных на складе размеров.
                    p.MinSize = p.MinSize == 0 ? stock.Keys.Min() : Math.Min(p.MinSize, stock.Keys.Min());
                    p.MaxSize = Math.Max(p.MaxSize, stock.Keys.Max());
                    foreach (var row in p.Stock.ToList())
                    {
                        if (stock.ContainsKey(row.ShoeSize)) row.Quantity = stock[row.ShoeSize];
                        else Core.DB.Stock.Remove(row);
                    }
                    foreach (var pair in stock)
                    {
                        if (!p.Stock.Any(s => s.ShoeSize == pair.Key))
                            p.Stock.Add(new Stock { Article = p.Article, ShoeSize = pair.Key, Quantity = pair.Value });
                    }
                    if (photo != null)
                    {
                        oldPhoto = p.Photo;
                        p.Photo = Guid.NewGuid().ToString("N") + ".png";
                        Directory.CreateDirectory(Core.Images);
                        newPath = Path.Combine(Core.Images, p.Photo);
                        var encoder = new PngBitmapEncoder();
                        encoder.Frames.Add(BitmapFrame.Create(photo));
                        using (var stream = File.Create(newPath)) encoder.Save(stream);
                    }
                    Core.DB.SaveChanges();
                    transaction.Commit();
                }
            }
            catch
            {
                if (newPath != null) File.Delete(newPath);
                throw;
            }
            finally { Core.Reset(); }
            RemoveUnused(oldPhoto);
        }

        public static void Delete(Product item)
        {
            if (!Core.IsAdmin) throw new InvalidOperationException("Войдите как администратор.");
            string oldPhoto;
            try
            {
                using (var transaction = Core.DB.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    if (Core.DB.OrderItem.Any(i => i.Article == item.Article))
                        throw new InvalidOperationException("Товар входит в заказ. Удаление запрещено.");
                    var p = Core.DB.Product.Include(x => x.Stock).Single(x => x.ProductID == item.ProductID && x.Article == item.Article);
                    oldPhoto = p.Photo;
                    Core.DB.Stock.RemoveRange(p.Stock.ToList());
                    Core.DB.Product.Remove(p);
                    Core.DB.SaveChanges();
                    transaction.Commit();
                }
            }
            finally { Core.Reset(); }
            RemoveUnused(oldPhoto);
        }

        private static void RemoveUnused(string name)
        {
            if (string.IsNullOrEmpty(name) || name.StartsWith("Icon.", StringComparison.OrdinalIgnoreCase)
                || name.Equals("picture.png", StringComparison.OrdinalIgnoreCase)) return;
            try
            {
                if (Path.GetFileName(name) == name && !Core.DB.Product.Any(p => p.Photo == name))
                    File.Delete(Path.Combine(Core.Images, name));
            }
            catch (Exception) { Core.Error("Данные сохранены. Проверьте доступ к старому фото в Images: " + name); }
        }
    }
}
