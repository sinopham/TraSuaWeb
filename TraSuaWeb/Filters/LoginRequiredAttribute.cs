using System.Web.Mvc;
using System.Web.Routing;

namespace TraSuaWeb.Filters
{
    // Chua dang nhap (Session["UserId"] rong) thi chuyen ve trang Login
    public class LoginRequiredAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["UserId"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Account", action = "Login" }));
            }
        }
    }
}
