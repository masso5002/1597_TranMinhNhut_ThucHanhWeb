using System.ComponentModel.DataAnnotations;

namespace WebBanHang.Models
{
    public class Voucher
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã voucher")]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string DiscountType { get; set; } = "Percent";
        // Percent, Amount, FreeShip

        [Range(0, 100000000)]
        public decimal Value { get; set; }

        public decimal MinOrderAmount { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public DateTime StartDate { get; set; } = DateTime.Now;

        public DateTime EndDate { get; set; } = DateTime.Now.AddMonths(1);
    }
}