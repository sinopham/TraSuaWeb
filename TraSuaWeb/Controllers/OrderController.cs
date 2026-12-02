using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TraSuaWeb.Filters;
using TraSuaWeb.Helpers;
using TraSuaWeb.Models;

namespace TraSuaWeb.Controllers
{
    [LoginRequired]
    public class OrderController : Controller
    {
        private TraSuaContext db = new TraSuaContext();

        // Thanh toan: tao don hang tu gio hang
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout()
        {
            var cart = CartHelper.GetCart(Session);
            if (cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            var order = new Order
            {
                UserId = (int)Session["UserId"],
                OrderDate = DateTime.Now
            };

            decimal total = 0;
            foreach (var item in cart)
            {
                // Lay gia that tu DB, khong tin gia luu trong Session
                var product = db.Products.Find(item.ProductId);
                if (product == null) continue;

                order.OrderDetails.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    UnitPrice = product.Price,
                    Quantity = item.Quantity
                });
                total += product.Price * item.Quantity;
            }

            if (order.OrderDetails.Count == 0)
            {
                CartHelper.Clear(Session);
                return RedirectToAction("Index", "Cart");
            }

            order.TotalAmount = total;
            db.Orders.Add(order);
            db.SaveChanges();   // luu Order + OrderDetails trong cung 1 transaction

            CartHelper.Clear(Session);
            return RedirectToAction("Invoice", new { id = order.OrderId });
        }

        // Hoa don
        public ActionResult Invoice(int id)
        {
            int userId = (int)Session["UserId"];

            var order = db.Orders
                .Include(o => o.OrderDetails.Select(d => d.Product))
                .FirstOrDefault(o => o.OrderId == id && o.UserId == userId);

            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
