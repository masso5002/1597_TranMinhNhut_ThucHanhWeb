using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebBanHang.Data;
using WebBanHang.Repositories;
using System.Linq;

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

        public IActionResult Index()
        {
            ViewBag.TotalProducts = _productRepository.GetAll().Count();
            ViewBag.TotalCategories = _categoryRepository.GetAll().Count();
            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalRevenue = _context.Orders
                .Where(o => o.Status == "Confirmed" || o.Status == "Shipping" || o.Status == "Delivered")
                .Sum(o => (decimal?)o.TotalPrice) ?? 0;
            return View();
        }
    }
}
