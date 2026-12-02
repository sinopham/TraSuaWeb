using System.Linq;
using System.Web.Mvc;
using TraSuaWeb.Filters;
using TraSuaWeb.Helpers;
using TraSuaWeb.Models;

namespace TraSuaWeb.Controllers
{
    [LoginRequired]
    public class CartController : Controller
    {
        private TraSuaContext db = new TraSuaContext();


        public ActionResult Index()
        {
            var cart = CartHelper.GetCart(Session);
            ViewBag.Total = cart.Sum(i => i.SubTotal);
            return View(cart);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(int id)
        {
            var product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            var cart = CartHelper.GetCart(Session);
            var item = cart.FirstOrDefault(i => i.ProductId == id);
            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }
            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(int id)
        {
            var cart = CartHelper.GetCart(Session);
            cart.RemoveAll(i => i.ProductId == id);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
