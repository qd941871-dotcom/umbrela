using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using MayMo.Models;

namespace MayMo.Controllers
{
    public class CartController : ShopController
    {
        public ActionResult Index() => View(Basket);
        public ActionResult Panel() => PartialView("_Bag", Basket);

        private ActionResult Updated(string warning = null)
        {
            if (warning != null) TempData["Warning"] = warning;
            if (Request.IsAjaxRequest()) return PartialView("_Bag", Basket);
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Add(int id, int? toppingId, int quantity)
        {
            if (!ModelState.IsValid) return Updated("Vui lòng kiểm tra lựa chọn.");
            var drink = Db.Drinks.Include(d => d.Toppings).SingleOrDefault(d => d.Id == id);
            var item = CartItem.From(drink, toppingId, quantity);
            if (item == null) return Updated("Món hoặc lựa chọn này hiện không có. Bạn chọn lại nhé.");
            var existing = Basket.Find(id, toppingId);
            if (existing != null)
            {
                if (existing.Quantity + quantity > 99) return Updated("Mỗi lựa chọn tối đa 99 ly.");
                item.Quantity += existing.Quantity;
                Basket.Items.Remove(existing);
            }
            Basket.Items.Add(item);
            Basket.Changed();
            return Updated();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Change(int id, int? toppingId, int quantity)
        {
            var item = Basket.Find(id, toppingId);
            if (!ModelState.IsValid || item == null || quantity < 0 || quantity > 99)
                return Updated("Hãy kiểm tra lại số ly trong giỏ.");
            if (quantity == 0) Basket.Items.Remove(item);
            else item.Quantity = quantity;
            Basket.Changed();
            return Updated();
        }
    }
}
