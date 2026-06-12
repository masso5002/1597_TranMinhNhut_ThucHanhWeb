using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Data;
using WebBanHang.Repositories;

namespace WebBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ApplicationDbContext _context;

        public DashboardController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            ApplicationDbContext context)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Chỉ lấy đơn hợp lệ để tính doanh thu.
            // Không tính Pending, PaymentPending, Cancelled.
            // Không dùng Contains để tránh lỗi SQL Server cũ.
            var paidOrders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderDetails!)
                    .ThenInclude(od => od.Product)
                .Where(o =>
                    o.Status == "Confirmed" ||
                    o.Status == "Shipping" ||
                    o.Status == "Delivered")
                .ToListAsync();

            var paidOrderCount = paidOrders.Count;
            var totalRevenue = paidOrders.Sum(o => o.TotalPrice);

            ViewBag.TotalProducts = _productRepository.GetAll().Count();
            ViewBag.TotalCategories = _categoryRepository.GetAll().Count();

            ViewBag.TotalOrders = paidOrderCount;
            ViewBag.TotalRevenue = totalRevenue;

            ViewBag.Aov = paidOrderCount > 0
                ? totalRevenue / paidOrderCount
                : 0m;

            // Project chưa có tracking lượt truy cập nên để demo.
            ViewBag.ConversionRate = paidOrderCount > 0
                ? 3.8m
                : 0m;

            var today = DateTime.Today;
            var fromDate = today.AddDays(-6);

            var revenueByDay = paidOrders
                .Where(o => o.OrderDate.Date >= fromDate && o.OrderDate.Date <= today)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Revenue = g.Sum(o => o.TotalPrice)
                })
                .ToList();

            var chartLabels = new List<string>();
            var chartValues = new List<decimal>();

            for (var date = fromDate; date <= today; date = date.AddDays(1))
            {
                chartLabels.Add(date.ToString("dd/MM"));

                var dayRevenue = revenueByDay
                    .FirstOrDefault(x => x.Date == date)?.Revenue ?? 0m;

                chartValues.Add(dayRevenue);
            }

            ViewBag.ChartLabels = chartLabels;
            ViewBag.ChartValues = chartValues;

            var topProducts = paidOrders
                .Where(o => o.OrderDetails != null)
                .SelectMany(o => o.OrderDetails!)
                .GroupBy(od => new
                {
                    od.ProductId,
                    ProductName = od.Product != null ? od.Product.Name : "Sản phẩm"
                })
                .Select(g => new
                {
                    ProductName = g.Key.ProductName,
                    Quantity = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Price * x.Quantity)
                })
                .OrderByDescending(x => x.Quantity)
                .Take(5)
                .ToList();

            ViewBag.TopProducts = topProducts;

            return View();
        }
    }
}