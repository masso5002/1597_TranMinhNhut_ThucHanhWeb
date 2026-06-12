using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using WebBanHang.Data;

namespace WebBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    [Route("Admin/Order")]
    [Route("Admin/Orders")]
    public class OrderController : Controller
    {
        private static readonly HashSet<string> AllowedStatuses = new()
        {
            "PaymentPending",
            "Pending",
            "Confirmed",
            "Shipping",
            "Delivered",
            "Cancelled"
        };

        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string? status)
        {
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            ViewBag.CurrentStatus = status;
            ViewBag.StatusOptions = AllowedStatuses.ToList();

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            ViewBag.StatusOptions = AllowedStatuses.ToList();
            return View(order);
        }

        [HttpPost("UpdateStatus/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            if (!AllowedStatuses.Contains(status))
            {
                TempData["ErrorMessage"] = "Trạng thái đơn hàng không hợp lệ.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã cập nhật đơn #{id} sang trạng thái {GetStatusText(status)}.";
            var returnUrl = Request.Headers.Referer.ToString();
            return string.IsNullOrWhiteSpace(returnUrl)
                ? RedirectToAction(nameof(Index))
                : Redirect(returnUrl);
        }

        [HttpGet("ExportCsv")]
        public async Task<IActionResult> ExportCsv(string? status)
        {
            var query = _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            var orders = await query.OrderByDescending(o => o.OrderDate).ToListAsync();
            var csv = new StringBuilder();
            csv.AppendLine("OrderId,OrderDate,CustomerName,Phone,Address,Products,SubTotal,ShippingFee,Discount,Total,PaymentMethod,Status");

            foreach (var order in orders)
            {
                var products = string.Join(" | ", order.OrderDetails.Select(d => $"{d.Product?.Name ?? "Product"} x{d.Quantity}"));
                var address = $"{order.ShippingAddress}, {order.Ward}, {order.District}, {order.Province}";
                csv.AppendLine(string.Join(",", new[]
                {
                    Escape(order.Id.ToString()),
                    Escape(order.OrderDate.ToString("yyyy-MM-dd HH:mm")),
                    Escape(order.CustomerName),
                    Escape(order.CustomerPhone),
                    Escape(address),
                    Escape(products),
                    Escape(order.SubTotal.ToString("0.##")),
                    Escape(order.ShippingFee.ToString("0.##")),
                    Escape(order.DiscountAmount.ToString("0.##")),
                    Escape(order.TotalPrice.ToString("0.##")),
                    Escape(order.PaymentMethod),
                    Escape(GetStatusText(order.Status))
                }));
            }

            return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray(), "text/csv", "orders.csv");
        }

        [HttpPost("Accept/{id:int}")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Accept(int id) => UpdateStatus(id, "Confirmed");

        [HttpPost("StartShipping/{id:int}")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> StartShipping(int id) => UpdateStatus(id, "Shipping");

        [HttpPost("MarkAsDelivered/{id:int}")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> MarkAsDelivered(int id) => UpdateStatus(id, "Delivered");

        [HttpPost("Cancel/{id:int}")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Cancel(int id) => UpdateStatus(id, "Cancelled");

        private static string GetStatusText(string status) => (status?.Trim() ?? "Pending") switch
        {
            "PaymentPending" => "Chờ thanh toán",
            "Pending" => "Đang xử lý",
            "Confirmed" => "Đã gửi",
            "Shipping" => "Đang vận chuyển",
            "Delivered" => "Đã giao",
            "Cancelled" => "Đã hủy",
            var value => value
        };

        private static string Escape(string value)
        {
            value ??= string.Empty;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
