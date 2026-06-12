using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebBanHang.Data;
using WebBanHang.Extensions;
using WebBanHang.Models;
using WebBanHang.Repositories;

namespace WebBanHang.Controllers
{
    public class CartController : Controller
    {
        private const string CartSessionKey = "Cart";
        private const string VoucherSessionKey = "VoucherCode";
        private const decimal DefaultShippingFee = 30000m;

        private readonly IProductRepository _productRepository;
        private readonly ApplicationDbContext _context;

        public CartController(IProductRepository productRepository, ApplicationDbContext context)
        {
            _productRepository = productRepository;
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            var totals = CalculateTotals(cart);
            var cartIds = cart.Select(c => int.TryParse(c.Id, out var id) ? id : 0).ToList();

            ViewBag.SubTotal = totals.SubTotal;
            ViewBag.ShippingFee = totals.ShippingFee;
            ViewBag.Discount = totals.Discount;
            ViewBag.Total = totals.Total;
            ViewBag.VoucherCode = totals.VoucherCode;
            ViewBag.SuggestedProducts = _productRepository.GetAll()
                .Where(p => !cartIds.Contains(p.Id))
                .Take(4)
                .ToList();

            return View(cart);
        }

        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            if (quantity < 1)
            {
                quantity = 1;
            }

            var product = _productRepository.GetById(productId);
            if (product == null)
            {
                return NotFound();
            }

            var cart = GetCart();
            var cartItem = cart.FirstOrDefault(c => c.Id == productId.ToString());

            if (cartItem != null)
            {
                cartItem.Qty += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Id = product.Id.ToString(),
                    Name = product.Name,
                    PriceNum = product.Price,
                    PriceText = product.Price.ToString("N0") + " đ",
                    Img = string.IsNullOrWhiteSpace(product.ImageUrl) ? "/images/placeholder-product.png" : product.ImageUrl,
                    Qty = quantity
                });
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(string id)
        {
            var cart = GetCart();
            var itemToRemove = cart.FirstOrDefault(c => c.Id == id);
            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                SaveCart(cart);
            }

            if (!cart.Any())
            {
                HttpContext.Session.Remove(VoucherSessionKey);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CartSessionKey);
            HttpContext.Session.Remove(VoucherSessionKey);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyVoucher(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                TempData["VoucherError"] = "Vui lòng nhập mã khuyến mãi.";
                return RedirectToAction(nameof(Index));
            }

            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["VoucherError"] = "Giỏ hàng đang trống.";
                return RedirectToAction(nameof(Index));
            }

            code = code.Trim().ToUpperInvariant();
            var subTotal = GetSubTotal(cart);
            var voucher = FindValidVoucher(code, subTotal);

            if (voucher == null)
            {
                TempData["VoucherError"] = "Mã khuyến mãi không hợp lệ, hết hạn hoặc chưa đủ điều kiện.";
                return RedirectToAction(nameof(Index));
            }

            HttpContext.Session.SetString(VoucherSessionKey, voucher.Code);
            TempData["VoucherSuccess"] = $"Áp dụng mã {voucher.Code} thành công.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveVoucher()
        {
            HttpContext.Session.Remove(VoucherSessionKey);
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["PaymentFailed"] = "Giỏ hàng đang trống, vui lòng chọn sản phẩm trước khi thanh toán.";
                return RedirectToAction(nameof(Index));
            }

            var model = BuildCheckoutViewModel(cart);
            FillUserInfo(model);

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["PaymentFailed"] = "Không thể đặt hàng khi giỏ hàng trống.";
                return RedirectToAction(nameof(Index));
            }

            var totals = CalculateTotals(cart);
            model.Items = cart;
            model.SubTotal = totals.SubTotal;
            model.ShippingFee = totals.ShippingFee;
            model.Discount = totals.Discount;
            model.Total = totals.Total;
            model.VoucherCode = totals.VoucherCode;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }

            var order = new Order
            {
                UserId = userId,
                CustomerName = model.CustomerName.Trim(),
                CustomerEmail = model.CustomerEmail?.Trim() ?? string.Empty,
                CustomerPhone = model.CustomerPhone.Trim(),
                ShippingAddress = model.ShippingAddress.Trim(),
                Province = model.Province,
                District = model.District,
                Ward = model.Ward,
                PaymentMethod = model.PaymentMethod,
                Notes = model.Notes,
                OrderDate = DateTime.Now,
                SubTotal = totals.SubTotal,
                ShippingFee = totals.ShippingFee,
                DiscountAmount = totals.Discount,
                VoucherCode = totals.VoucherCode,
                TotalPrice = totals.Total,
                Status = IsOnlinePayment(model.PaymentMethod) ? "PaymentPending" : "Pending",
                OrderDetails = cart.Select(item => new OrderDetail
                {
                    ProductId = int.Parse(item.Id),
                    Quantity = item.Qty,
                    Price = item.PriceNum
                }).ToList()
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            if (IsOnlinePayment(model.PaymentMethod))
            {
                return RedirectToAction(nameof(PaymentDemo), new { orderId = order.Id });
            }

            HttpContext.Session.Remove(CartSessionKey);
            HttpContext.Session.Remove(VoucherSessionKey);
            return RedirectToAction(nameof(OrderSuccess), new { orderId = order.Id });
        }

        [Authorize]
        public IActionResult PaymentDemo(int orderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            if (!IsOnlinePayment(order.PaymentMethod))
            {
                return RedirectToAction(nameof(OrderSuccess), new { orderId = order.Id });
            }

            return View(order);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDemoPayment(int orderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            if (!IsOnlinePayment(order.PaymentMethod))
            {
                return BadRequest();
            }

            order.Status = "Pending";
            _context.SaveChanges();

            HttpContext.Session.Remove(CartSessionKey);
            HttpContext.Session.Remove(VoucherSessionKey);

            return RedirectToAction(nameof(OrderSuccess), new { orderId = order.Id });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FailDemoPayment(int orderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            order.Status = "Cancelled";
            _context.SaveChanges();

            TempData["PaymentFailed"] = "Thanh toán thất bại. Sản phẩm vẫn được giữ trong giỏ hàng, vui lòng thử lại.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public IActionResult OrderSuccess(int orderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefault(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(string id, int qty)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.Id == id);

            if (item == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Không tìm thấy sản phẩm trong giỏ hàng."
                });
            }

            item.Qty = Math.Max(1, qty);
            SaveCart(cart);

            var totals = CalculateTotals(cart);

            return Json(new
            {
                success = true,
                itemTotal = item.PriceNum * item.Qty,
                subTotal = totals.SubTotal,
                shippingFee = totals.ShippingFee,
                discount = totals.Discount,
                total = totals.Total
            });
        }

        private CheckoutViewModel BuildCheckoutViewModel(List<CartItem> cart)
        {
            var totals = CalculateTotals(cart);
            return new CheckoutViewModel
            {
                Items = cart,
                SubTotal = totals.SubTotal,
                ShippingFee = totals.ShippingFee,
                Discount = totals.Discount,
                Total = totals.Total,
                VoucherCode = totals.VoucherCode
            };
        }

        private void FillUserInfo(CheckoutViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return;
            }

            model.CustomerName = user.FullName;
            model.CustomerEmail = user.Email ?? string.Empty;
            model.CustomerPhone = user.PhoneNumber ?? string.Empty;
            model.ShippingAddress = user.Address ?? string.Empty;
        }

        private List<CartItem> GetCart()
        {
            return HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
        }

        private decimal GetSubTotal(List<CartItem> cart)
        {
            return cart.Sum(i => i.PriceNum * i.Qty);
        }

        private CartTotals CalculateTotals(List<CartItem> cart)
        {
            var subTotal = GetSubTotal(cart);
            var voucherCode = HttpContext.Session.GetString(VoucherSessionKey);
            var voucher = string.IsNullOrWhiteSpace(voucherCode) ? null : FindValidVoucher(voucherCode, subTotal);
            var shippingFee = subTotal > 0 ? DefaultShippingFee : 0m;
            var discount = 0m;

            if (voucher == null && !string.IsNullOrWhiteSpace(voucherCode))
            {
                HttpContext.Session.Remove(VoucherSessionKey);
                voucherCode = null;
            }

            if (voucher != null)
            {
                if (voucher.DiscountType == "Percent")
                {
                    discount = Math.Min(subTotal, subTotal * voucher.Value / 100m);
                }
                else if (voucher.DiscountType == "Amount")
                {
                    discount = Math.Min(voucher.Value, subTotal);
                }
                else if (voucher.DiscountType == "FreeShip")
                {
                    shippingFee = 0m;
                }
            }

            return new CartTotals(
                subTotal,
                shippingFee,
                discount,
                Math.Max(0, subTotal + shippingFee - discount),
                voucher?.Code ?? voucherCode);
        }

        private Voucher? FindValidVoucher(string code, decimal subTotal)
        {
            var now = DateTime.Now;
            code = code.Trim().ToUpperInvariant();

            return _context.Vouchers.FirstOrDefault(v =>
                v.Code == code &&
                v.IsActive &&
                v.StartDate <= now &&
                v.EndDate >= now &&
                subTotal >= v.MinOrderAmount);
        }

        private static bool IsOnlinePayment(string paymentMethod)
        {
            return paymentMethod == "CreditCard" || paymentMethod == "ApplePay" || paymentMethod == "EWallet" || paymentMethod == "BankTransfer";
        }

        private sealed record CartTotals(decimal SubTotal, decimal ShippingFee, decimal Discount, decimal Total, string? VoucherCode);
    }
}
