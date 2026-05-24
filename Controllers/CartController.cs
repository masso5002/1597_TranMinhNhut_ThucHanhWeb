using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebBanHang.Models;

namespace WebBanHang.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(string cartJson)
        {
            if (string.IsNullOrWhiteSpace(cartJson))
            {
                return RedirectToAction(nameof(Index));
            }

            var cartItems = JsonSerializer.Deserialize<List<CartItem>>(
                cartJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<CartItem>();

            if (!cartItems.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            var model = new CheckoutViewModel
            {
                Items = cartItems,
                Total = cartItems.Sum(item => item.PriceNum * item.Qty),
                CartJson = cartJson
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Complete(CheckoutViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.CartJson))
            {
                return RedirectToAction(nameof(Index));
            }

            var cartItems = JsonSerializer.Deserialize<List<CartItem>>(
                model.CartJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<CartItem>();

            if (!cartItems.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            model.Items = cartItems;
            model.Total = cartItems.Sum(item => item.PriceNum * item.Qty);
            model.OrderDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            return View(model);
        }
    }
}