using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Data;
using System.Threading.Tasks;
using System.Linq;

namespace WebBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Order
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // GET: /Admin/Order/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails!)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            if (order.Status != "Pending")
            {
                TempData["ErrorMessage"] = "Chỉ có thể chấp nhận đơn hàng đang chờ xử lý.";
                TempData["Error"] = "Chỉ có thể chấp nhận đơn hàng đang chờ xử lý.";
                return RedirectToAction(nameof(Details), new { id });
            }

            order.Status = "Confirmed";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã chấp nhận đơn hàng.";
            TempData["Success"] = "Đã chấp nhận đơn hàng.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StartShipping(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            if (order.Status != "Confirmed")
            {
                TempData["ErrorMessage"] = "Chỉ có thể giao hàng sau khi đơn đã được chấp nhận.";
                TempData["Error"] = "Chỉ có thể giao hàng sau khi đơn đã được chấp nhận.";
                return RedirectToAction(nameof(Details), new { id });
            }

            order.Status = "Shipping";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đơn hàng đã chuyển sang trạng thái đang giao.";
            TempData["Success"] = "Đơn hàng đã chuyển sang trạng thái đang giao.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsDelivered(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            if (order.Status == "Cancelled")
            {
                TempData["ErrorMessage"] = "Không thể hoàn thành đơn đã hủy.";
                TempData["Error"] = "Không thể hoàn thành đơn đã hủy.";
                return RedirectToAction(nameof(Details), new { id });
            }

            order.Status = "Delivered";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã cập nhật đơn hàng là đã giao.";
            TempData["Success"] = "Đã cập nhật đơn hàng là đã giao.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            if (order.Status == "Delivered")
            {
                TempData["ErrorMessage"] = "Không thể hủy đơn hàng đã giao.";
                TempData["Error"] = "Không thể hủy đơn hàng đã giao.";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (order.Status == "Cancelled")
            {
                TempData["ErrorMessage"] = "Đơn hàng này đã bị hủy trước đó.";
                TempData["Error"] = "Đơn hàng này đã bị hủy trước đó.";
                return RedirectToAction(nameof(Details), new { id });
            }

            order.Status = "Cancelled";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã hủy đơn hàng. Đơn này sẽ không được tính vào doanh thu.";
            TempData["Success"] = "Đã hủy đơn hàng. Đơn này sẽ không được tính vào doanh thu.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
