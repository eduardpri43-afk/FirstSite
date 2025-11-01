using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FirstSite.Data;
using FirstSite.Models;
using System;
using System.Linq;
using System.Collections.Generic;

namespace FirstSite.Controllers
{
    public class CartController : Controller
    {
        private readonly FirstSiteContext _context;

        public CartController(FirstSiteContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            int userId = GetUserId();
            if (userId == 0)
            {
                TempData["RedirectAfterLogin"] = "Cart";
                return RedirectToAction("Login", "User");
            }

            var items = _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == userId)
                .ToList();

            return View(items);
        }

        public IActionResult Add(int productId)
        {
            int userId = GetUserId();
            if (userId == 0)
            {
                TempData["RedirectAfterLogin"] = "Cart";
                return RedirectToAction("Login", "User");
            }

            if (!_context.Users.Any(u => u.Id == userId))
                return Content($"Користувач з ID {userId} не існує.");

            var cart = _context.Carts.FirstOrDefault(c => c.UserId == userId);
            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now
                };
                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            var existingItem = _context.CartItems
                .FirstOrDefault(ci => ci.ProductId == productId && ci.UserId == userId && ci.CartId == cart.Id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                var item = new CartItem
                {
                    ProductId = productId,
                    Quantity = 1,
                    UserId = userId,
                    CartId = cart.Id
                };
                _context.CartItems.Add(item);
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int itemId)
        {
            var item = _context.CartItems.FirstOrDefault(ci => ci.Id == itemId);
            if (item != null)
            {
                _context.CartItems.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Checkout()
        {
            int userId = GetUserId();
            if (userId == 0)
            {
                TempData["RedirectAfterLogin"] = "Cart";
                return RedirectToAction("Login", "User");
            }

            var cartItems = _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == userId)
                .ToList();

            if (cartItems.Count == 0)
                return RedirectToAction("Index");

            var total = cartItems.Sum(ci => ci.Product.Price * ci.Quantity);

            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.Now,
                TotalPrice = total,
                Items = cartItems.Select(ci => new OrderItem
                {
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    Price = ci.Product.Price
                }).ToList()
            };

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cartItems);
            _context.SaveChanges();

            return RedirectToAction("Index", "Payment", new { orderId = order.Id });
        }

        private int GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 0;
        }
    }
}