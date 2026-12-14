using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using MayMo.Models;

namespace MayMo.Controllers
{
    [Authorize]
    public class OrdersController : ShopController
    {
        public ActionResult Confirm()
        {
            if (Basket.Count == 0) return RedirectToAction("Index", "Cart");
            return View(Basket);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Pay(Guid requestId)
        {
            var user = CustomerId;
            using (var tx = Db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                // Yêu cầu gửi lại sau lần thanh toán thành công mở đúng hóa đơn cũ.
                var previous = Db.Orders.SingleOrDefault(o => o.CustomerId == user && o.RequestId == requestId);
                if (previous != null) return RedirectToAction("Receipt", new { id = previous.Id });
                if (Basket.Count == 0 || requestId != Basket.RequestId)
                {
                    TempData["Warning"] = "Giỏ hàng đã thay đổi. Bạn xem lại trước khi xác nhận nhé.";
                    return RedirectToAction("Index", "Cart");
                }
                var ids = Basket.Items.Select(i => i.DrinkId).ToList();
                var drinks = Db.Drinks.Include(d => d.Toppings).Where(d => ids.Contains(d.Id)).ToList();
                if (!Basket.Matches(drinks))
                {
                    TempData["Warning"] = "Thực đơn vừa thay đổi. Hãy gỡ món cũ và chọn lại từ thực đơn.";
                    return RedirectToAction("Index", "Cart");
                }

                var order = new Order
                {
                    CustomerId = user, CreatedUtc = DateTime.UtcNow,
                    Total = Basket.Total, RequestId = requestId
                };
                foreach (var item in Basket.Items)
                    order.Lines.Add(new OrderLine
                    {
                        DrinkId = item.DrinkId, DrinkName = item.Name, Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice, ToppingName = item.Topping
                    });
                Db.Orders.Add(order);
                Db.SaveChanges();
                tx.Commit();
                Session.Remove("Basket");
                return RedirectToAction("Receipt", new { id = order.Id });
            }
        }

        public ActionResult Receipt(int id = 0)
        {
            var user = CustomerId;
            var order = Db.Orders.Include(o => o.Lines).SingleOrDefault(o => o.Id == id && o.CustomerId == user);
            if (order == null) return Unavailable();
            return View(order);
        }

        public ActionResult History()
        {
            var user = CustomerId;
            ViewBag.Name = Db.Customers.Where(c => c.Id == user).Select(c => c.FullName).SingleOrDefault();
            ViewBag.TotalSpent = TotalSpent(user);
            return View(Db.Orders.Where(o => o.CustomerId == user).OrderByDescending(o => o.Id).ToList());
        }

        private long TotalSpent(int user)
        {
            const string sql = "SELECT COALESCE(SUM(CAST(Total AS bigint)), 0) FROM dbo.Orders WHERE CustomerId=@id";
            using (var connection = new SqlConnection(Db.Database.Connection.ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = user;
                connection.Open();
                return (long)command.ExecuteScalar();
            }
        }
    }
}
