using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FirstSite.Data;
using FirstSite.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FirstSite.Controllers
{
    public class UserOrdersController : Controller
    {
        private readonly FirstSiteContext _context;

        public UserOrdersController(FirstSiteContext context)
        {
            _context = context;
        }

        // GET: /UserOrders
        public async Task<IActionResult> Index()
        {
            int userId = GetUserId();
            if (userId == 0)
                return RedirectToAction("Login", "Account");

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.Items)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            // Явно вказуємо шлях до Views/Order/Index.cshtml
            return View("~/Views/Order/Index.cshtml", orders);
        }

        // GET: /UserOrders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            int userId = GetUserId();
            if (userId == 0)
                return RedirectToAction("Login", "Account");

            var order = await _context.Orders
                .Include(o => o.Items)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
                return NotFound();

            // Явно вказуємо шлях до Views/Order/Details.cshtml
            return View("~/Views/Order/Details.cshtml", order);
        }

        private int GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 0;
        }
    }
}