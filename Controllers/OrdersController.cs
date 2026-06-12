using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebBanHang.Data;
using WebBanHang.Extensions;
using WebBanHang.Models;

namespace WebBanHang.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private const string CartSessionKey = "Cart";
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var myOrders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var deliveredTotal = myOrders
                .Where(o => o.Status == "Delivered")
                .Sum(o => o.TotalPrice);

            var rewardPoints = (int)(deliveredTotal / 10000m);
            ViewBag.RewardPoints = rewardPoints;
            ViewBag.MemberTier = rewardPoints switch
            {
                >= 5000 => "Master",
                >= 3000 => "Kim cương",
                >= 1500 => "Bạch kim",
                >= 800 => "Vàng",
                >= 400 => "Bạc",
                >= 200 => "Đồng",
                _ => "Sắt"
            };

            return View(myOrders);
        }

        public async Task<IActionResult> MyOrders(int? id, int? orderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var targetOrderId = orderId ?? id;

            if (targetOrderId == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == targetOrderId && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReOrder(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();

            foreach (var detail in order.OrderDetails.Where(d => d.Product != null))
            {
                var product = detail.Product!;
                var cartItem = cart.FirstOrDefault(c => c.Id == product.Id.ToString());
                if (cartItem == null)
                {
                    cart.Add(new CartItem
                    {
                        Id = product.Id.ToString(),
                        Name = product.Name,
                        PriceNum = product.Price,
                        PriceText = product.Price.ToString("N0") + " đ",
                        Img = string.IsNullOrWhiteSpace(product.ImageUrl) ? "/images/placeholder-product.png" : product.ImageUrl,
                        Qty = detail.Quantity
                    });
                }
                else
                {
                    cartItem.Qty += detail.Quantity;
                }
            }

            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
            TempData["PaymentFailed"] = $"Đã thêm lại sản phẩm từ đơn #{order.Id} vào giỏ hàng.";

            return RedirectToAction("Index", "Cart");
        }
    }
}
