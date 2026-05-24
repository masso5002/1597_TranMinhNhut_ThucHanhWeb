using System.Collections.Generic;

namespace WebBanHang.Models
{
    public class CheckoutViewModel
    {
        public string CustomerName { get; set; } = string.Empty;

        public string CustomerPhone { get; set; } = string.Empty;

        public string CustomerAddress { get; set; } = string.Empty;

        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public decimal Total { get; set; }

        public string OrderDate { get; set; } = string.Empty;

        public string CartJson { get; set; } = string.Empty;
    }
}