namespace WebBanHang.Models
{
    public class CartItem
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal PriceNum { get; set; }

        public string PriceText { get; set; } = string.Empty;

        public string Img { get; set; } = string.Empty;

        public int Qty { get; set; }
    }
}