using FirstSite.Data;
using FirstSite.Interfaces;
using FirstSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstSite.Controllers
{
    public class AdminController : Controller
    {
        private readonly IProductRepository _repo;
        private readonly FirstSiteContext _context;

        public AdminController(IProductRepository repo, FirstSiteContext context)
        {
            _repo = repo;
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }

        public IActionResult Panel()
        {
            if (!IsAdmin()) return Unauthorized();
            var products = _repo.GetAll(null, null, null);
            return View(products);
        }

        public IActionResult CreateProduct()
        {
            if (!IsAdmin()) return Unauthorized();
            return View(new Product());
        }

        [HttpPost]
        public IActionResult CreateProduct(Product model)
        {
            if (!IsAdmin()) return Unauthorized();
            if (string.IsNullOrWhiteSpace(model.Name) || model.Price <= 0)
            {
                ViewBag.Error = "Заповніть всі поля правильно";
                return View(model);
            }

            _repo.Add(model);
            return RedirectToAction("Panel");
        }

        public IActionResult Dashboards()
        {
            if (!IsAdmin()) return Unauthorized();
            return View();
        }

        // 📈 Таймлайн продажів
        [HttpGet]
        public JsonResult GetSalesTimeline(DateTime from, DateTime to)
        {
            to = to.Date.AddDays(1).AddSeconds(-1);

            var timeline = _context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .Where(o => o.CreatedAt >= from && o.CreatedAt <= to)
                .Select(o => new {
                    Timestamp = o.CreatedAt,
                    Total = o.TotalPrice > 0 ? o.TotalPrice : o.Items.Sum(i => i.Price * i.Quantity)
                })
                .OrderBy(o => o.Timestamp)
                .ToList();

            foreach (var o in timeline)
            {
                Console.WriteLine($"[Timeline] {o.Timestamp}: {o.Total} грн");
            }

            return Json(timeline);
        }

        // 🧾 Покупки по клієнтах — через OrderItems
        [HttpGet]
        public JsonResult GetClientSpendings(DateTime from, DateTime to)
        {
            to = to.Date.AddDays(1).AddSeconds(-1);

            var items = _context.OrderItems
                .Include(oi => oi.Order).ThenInclude(o => o.User)
                .Include(oi => oi.Product)
                .Where(oi => oi.Order.CreatedAt >= from && oi.Order.CreatedAt <= to && oi.Order.User != null)
                .ToList();

            foreach (var oi in items)
            {
                Console.WriteLine($"[DEBUG] Email={oi.Order.User?.Email}, Product={oi.Product?.Name}, Price={oi.Price}, ProductPrice={oi.Product?.Price}, Qty={oi.Quantity}");
            }

            var clients = items
                .GroupBy(oi =>
                    !string.IsNullOrWhiteSpace(oi.Order.User.Name)
                        ? oi.Order.User.Name
                        : (!string.IsNullOrWhiteSpace(oi.Order.User.Email) ? oi.Order.User.Email : $"User#{oi.Order.User.Id}")
                )
                .Select(g => new {
                    Name = g.Key,
                    TotalSpent = g.Sum(oi =>
                        (oi.Price > 0 ? oi.Price : (oi.Product?.Price ?? 0)) * oi.Quantity
                    )
                })
                .OrderByDescending(x => x.TotalSpent)
                .ToList();

            foreach (var c in clients)
            {
                Console.WriteLine($"[ClientSpendings] Name={c.Name}, Total={c.TotalSpent}");
            }

            return Json(clients);
        }

        // 📋 Деталі замовлень
        [HttpGet]
        public JsonResult GetOrderDetails(DateTime from, DateTime to)
        {
            to = to.Date.AddDays(1).AddSeconds(-1);

            var rawItems = _context.OrderItems
                .Include(oi => oi.Order).ThenInclude(o => o.User)
                .Include(oi => oi.Product)
                .Where(oi => oi.Order.CreatedAt >= from && oi.Order.CreatedAt <= to)
                .ToList();

            var details = rawItems.Select(oi => new {
                Email = oi.Order.User?.Email ?? "—",
                ProductName = oi.Product?.Name ?? "—",
                Quantity = oi.Quantity,
                Price = oi.Price > 0 ? oi.Price : (oi.Product?.Price ?? 0),
                Total = (oi.Price > 0 ? oi.Price : (oi.Product?.Price ?? 0)) * oi.Quantity,
                Date = oi.Order.CreatedAt
            })
            .OrderByDescending(x => x.Date)
            .ToList();

            foreach (var oi in rawItems)
            {
                Console.WriteLine($"[OrderItem] Email={oi.Order.User?.Email}, Product={oi.Product?.Name}, Price={oi.Price}, ProductPrice={oi.Product?.Price}, Qty={oi.Quantity}");
            }

            return Json(details);
        }

        // 🔍 Тестові замовлення
        [HttpGet]
        public JsonResult GetTestOrders()
        {
            var orders = _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new {
                    o.Id,
                    o.CreatedAt,
                    Total = o.TotalPrice,
                    User = o.User != null ? o.User.Email : "—"
                })
                .Take(10)
                .ToList();

            return Json(orders);
        }
    }
}