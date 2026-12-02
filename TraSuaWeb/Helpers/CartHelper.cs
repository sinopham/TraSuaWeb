using System.Collections.Generic;
using System.Web;
using TraSuaWeb.Models;

namespace TraSuaWeb.Helpers
{
    public static class CartHelper
    {
        private const string CartKey = "Cart";

        public static List<CartItem> GetCart(HttpSessionStateBase session)
        {
            var cart = session[CartKey] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                session[CartKey] = cart;
            }
            return cart;
        }

        public static void Clear(HttpSessionStateBase session)
        {
            session[CartKey] = null;
        }
    }
}
