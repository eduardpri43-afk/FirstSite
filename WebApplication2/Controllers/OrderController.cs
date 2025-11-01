using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FirstSite.Data;
using FirstSite.Models;
using System;
using System.Linq;
using System.Collections.Generic;

namespace FirstSite.Controllers
{
    public class OrderController : Controller
    {
        private readonly FirstSiteContext _context;

        public OrderController(FirstSiteContext context)
        {
            _context = context;
        }

        // 📦 Створення замовлення з кошика
        public IActionResult Create()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
                return Unauthorized();

            var cartItems = _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == userId)
                .ToList();

            if (!cartItems.Any())
                return Content("Кошик порожній");

            var orderItems = new List<OrderItem>();
            decimal total = 0;

            foreach (var item in cartItems)
            {
                var product = item.Product;
                if (product == null)
                    return StatusCode(500, $"Товар з ID {item.ProductId} не знайдено.");

                if (product.Stock < item.Quantity)
                    return Content($"Недостатньо товару \"{product.Name}\" на складі.");

                product.Stock -= item.Quantity;

                var price = product.Price;
                total += price * item.Quantity;

                orderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = price
                });
            }

            var order = new Order
            {
                UserId = userId.Value,
                CreatedAt = DateTime.Now,
                TotalPrice = total,
                Items = orderItems
            };

            Console.WriteLine($"[OrderController] Створено замовлення: TotalPrice = {order.TotalPrice}");

            try
            {
                _context.Orders.Add(order);
                _context.CartItems.RemoveRange(cartItems);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Помилка при оформленні замовлення: {ex.Message}");
            }

            return RedirectToAction("Details", new { id = order.Id });
        }

        // 📄 Перегляд замовлення
        public IActionResult Details(int id)
        {
            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound();

            // 🔻 Підтягуємо продукти вручну
            var productIds = order.Items.Select(i => i.ProductId).ToList();
            var products = _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionary(p => p.Id);

            foreach (var item in order.Items)
            {
                if (products.TryGetValue(item.ProductId, out var product))
                    item.Product = product;
            }

            return View(order);
        }
    }
}