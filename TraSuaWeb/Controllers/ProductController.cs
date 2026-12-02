using System.Linq;
using System.Net;
using System.Web.Mvc;
using TraSuaWeb.Filters;
using TraSuaWeb.Models;

namespace TraSuaWeb.Controllers
{
    [LoginRequired]
    public class ProductController : Controller
    {
        private TraSuaContext db = new TraSuaContext();

        // Danh sach san pham
        public ActionResult Index()
        {
            var products = db.Products.OrderBy(p => p.ProductName).ToList();
            return View(products);
        }

        // Chi tiet san pham
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
