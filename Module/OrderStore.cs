using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;

namespace Module
{
    internal static class OrderStore
    {
        public static List<SalesOrder> Load()
        {
            if (!Core.CanViewOrders) throw new InvalidOperationException("Нет доступа к заказам.");
            return Core.DB.SalesOrder.AsNoTracking().Include(o => o.OrderItem.Select(i => i.Product))
                .Include(o => o.PickupPoint).Include(o => o.OrderStatus)
                .OrderByDescending(o => o.SalesOrderID).ToList();
        }

        private static void RequireAdmin()
        {
            if (!Core.IsAdmin) throw new InvalidOperationException("Изменять заказы может только администратор.");
        }

        private static SalesOrder Find(int id)
        {
            var order = Core.DB.SalesOrder.Include(o => o.OrderItem).SingleOrDefault(o => o.SalesOrderID == id);
            if (order == null) throw new InvalidOperationException("Заказ удалён. Откройте список заново.");
            return order;
        }

        public static void Save(SalesOrder input, Dictionary<string,int> lines)
        {
            RequireAdmin();
            if (lines.Count == 0 || lines.Values.Any(q => q < 1))
                throw new InvalidOperationException("Добавьте товар и укажите положительное количество.");
            if (input.DeliveryDate < input.OrderDate)
                throw new InvalidOperationException("Дата выдачи не может быть раньше даты заказа.");
            try
            {
                using (var transaction = Core.DB.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    SalesOrder order;
                    if (input.SalesOrderID == 0)
                    {
                        order = new SalesOrder();
                        order.SalesOrderID = (Core.DB.SalesOrder.Max(o => (int?)o.SalesOrderID) ?? 0) + 1;
                        Core.DB.SalesOrder.Add(order);
                    }
                    else order = Find(input.SalesOrderID);
                    if (!input.OrderDate.HasValue && (input.SalesOrderID == 0 || order.OrderDate.HasValue))
                        throw new InvalidOperationException("Укажите дату заказа.");
                    order.OrderDate = input.OrderDate;
                    order.DeliveryDate = input.DeliveryDate;
                    order.AppUserID = input.AppUserID;
                    order.OrderStatusID = input.OrderStatusID;
                    order.PickupPointID = input.PickupPointID;
                    order.PickupCode = input.PickupCode;
                    if (order.OrderDate.HasValue) order.ImportNote = null;
                    // Артикул входит в составной ключ, поэтому замену оформляем удалением и добавлением.
                    foreach (var existing in order.OrderItem.ToList())
                    {
                        if (lines.ContainsKey(existing.Article)) existing.Quantity = lines[existing.Article];
                        else Core.DB.OrderItem.Remove(existing);
                    }
                    foreach (var line in lines)
                    {
                        if (!order.OrderItem.Any(i => i.Article == line.Key))
                            order.OrderItem.Add(new OrderItem { SalesOrderID = order.SalesOrderID, Article = line.Key, Quantity = line.Value });
                    }
                    Core.DB.SaveChanges();
                    transaction.Commit();
                }
            }
            finally { Core.Reset(); }
        }

        public static void Delete(int id)
        {
            RequireAdmin();
            try
            {
                using (var transaction = Core.DB.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    var order = Find(id);
                    Core.DB.OrderItem.RemoveRange(order.OrderItem.ToList());
                    Core.DB.SalesOrder.Remove(order);
                    Core.DB.SaveChanges();
                    transaction.Commit();
                }
            }
            finally { Core.Reset(); }
        }
    }
}

