using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Data;
using WebBanHang.Models;

namespace WebBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class VoucherController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VoucherController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vouchers = await _context.Vouchers
                .OrderByDescending(v => v.Id)
                .ToListAsync();

            return View(vouchers);
        }

        public IActionResult Create()
        {
            return View(new Voucher
            {
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(1),
                IsActive = true,
                DiscountType = "Percent"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Voucher voucher)
        {
            voucher.Code = voucher.Code.Trim().ToUpper();

            var isDuplicate = await _context.Vouchers
                .AnyAsync(v => v.Code == voucher.Code);

            if (isDuplicate)
            {
                ModelState.AddModelError("Code", "Mã voucher này đã tồn tại.");
            }

            if (!ModelState.IsValid)
            {
                return View(voucher);
            }

            _context.Vouchers.Add(voucher);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}