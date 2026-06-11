using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebBanHang.Extensions;
using WebBanHang.Models;
using WebBanHang.Repositories;
using WebBanHang.Data;
using System.Security.Claims;

namespace WebBanHang.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ApplicationDbContext _context;

        public CartController(IProductRepository productRepository, ApplicationDbContext context)
        {
            _productRepository = productRepository;
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            return View(cart);
        }

        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            var product = _productRepository.GetById(productId);
            if (product == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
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
                    Img = product.ImageUrl ?? "/images/default.png",
                    Qty = quantity
                });
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult RemoveFromCart(string id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart != null)
            {
                var itemToRemove = cart.FirstOrDefault(c => c.Id == id);
                if (itemToRemove != null)
                {
                    cart.Remove(itemToRemove);
                    HttpContext.Session.SetObjectAsJson("Cart", cart);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove("Cart");
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart == null || !cart.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            var model = new CheckoutViewModel
            {
                Items = cart,
                Total = cart.Sum(item => item.PriceNum * item.Qty)
            };

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var user = _context.Users.FirstOrDefault(u => u.Id == userId);
                if (user != null)
                {
                    model.CustomerName = user.FullName;
                    model.CustomerEmail = user.Email ?? string.Empty;
                    model.CustomerPhone = user.PhoneNumber ?? string.Empty;
                    model.ShippingAddress = user.Address ?? string.Empty;
                }
            }

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart == null || !cart.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null) return Unauthorized();

                var order = new Order
                {
                    UserId = userId,
                    CustomerName = model.CustomerName,
                    CustomerEmail = model.CustomerEmail,
                    CustomerPhone = model.CustomerPhone,
                    ShippingAddress = model.ShippingAddress,
                    Notes = model.Notes,
                    OrderDate = DateTime.Now,
                    TotalPrice = cart.Sum(i => i.PriceNum * i.Qty),
                    Status = "Pending",
                    OrderDetails = new List<OrderDetail>()
                };

                foreach (var item in cart)
                {
                    order.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = int.Parse(item.Id),
                        Quantity = item.Qty,
                        Price = item.PriceNum
                    });
                }

                _context.Orders.Add(order);
                _context.SaveChanges();

                HttpContext.Session.Remove("Cart");

                return RedirectToAction("Complete", new { orderId = order.Id });
            }

            model.Items = cart;
            model.Total = cart.Sum(item => item.PriceNum * item.Qty);
            return View(model);
        }

        public IActionResult Complete(int orderId)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }
    }
}