using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using MayMo.Models;

namespace MayMo.Controllers
{
    public class AccountController : ShopController
    {
        [Authorize, ActionName("Profile")]
        public ActionResult MyProfile()
        {
            var id = CustomerId;
            var account = Db.Customers.SingleOrDefault(c => c.Id == id);
            if (account == null)
            {
                FormsAuthentication.SignOut();
                return RedirectToAction("Login");
            }
            return View(account);
        }

        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        private ActionResult SignIn(Customer customer, string returnUrl)
        {
            FormsAuthentication.SetAuthCookie(customer.Id.ToString(), false);
            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("History", "Orders");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Login(LoginInput input, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(input);
            var email = input.Email.Trim().ToLowerInvariant();
            var customer = Db.Customers.SingleOrDefault(c => c.Email == email);
            if (customer != null && Passwords.Matches(input.Password, customer.PasswordHash))
                return SignIn(customer, returnUrl);
            ModelState.AddModelError("", "Email hoặc mật khẩu chưa đúng.");
            return View(input);
        }

        public ActionResult Register(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Register(RegisterInput input, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(input);
            var customer = new Customer
            {
                FullName = input.FullName.Trim(), Email = input.Email.Trim().ToLowerInvariant(),
                PasswordHash = Passwords.Hash(input.Password)
            };
            Db.Customers.Add(customer);
            try { Db.SaveChanges(); }
            catch (DbUpdateException ex) when (ex.GetBaseException() is SqlException sql &&
                                              (sql.Number == 2627 || sql.Number == 2601))
            {
                ModelState.AddModelError("Email", "Email này đã đăng ký. Bạn đăng nhập nhé.");
                return View(input);
            }
            return SignIn(customer, returnUrl);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }
    }
}
