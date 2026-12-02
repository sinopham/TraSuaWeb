using System;

namespace TraSuaWeb.Models
{
    // Dong trong gio hang, luu trong Session (khong co bang rieng trong DB)
    [Serializable]
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public decimal SubTotal
        {
            get { return Price * Quantity; }
        }
    }
}
