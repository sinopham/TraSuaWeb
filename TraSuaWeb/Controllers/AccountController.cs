using System.Linq;
using System.Web.Mvc;
using TraSuaWeb.Helpers;
using TraSuaWeb.Models;

namespace TraSuaWeb.Controllers
{
    public class AccountController : Controller
    {
        private TraSuaContext db = new TraSuaContext();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return View();
            }

            string hash = PasswordHelper.Hash(password);
            username = username.Trim();

            var user = db.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == hash);
            if (user == null)
            {
                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu.";
                return View();
            }

            Session["UserId"] = user.UserId;
            Session["FullName"] = user.FullName;
            return RedirectToAction("Index", "Product");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
