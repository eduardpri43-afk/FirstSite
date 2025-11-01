using FirstSite.Data;
using FirstSite.Interfaces;
using FirstSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstSite.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _repo;
        private readonly FirstSiteContext _context;

        public ProductController(IProductRepository repo, FirstSiteContext context)
        {
            _repo = repo;
            _context = context;
        }

        // 🔧 Додано: підтримка маршруту /Product/Category/{name}
        public IActionResult Category(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return RedirectToAction("Index");

            return RedirectToAction("Index", new { category = name });
        }

        public IActionResult Index(string? search, string? sortOrder, string? category)
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            ViewBag.CartCount = 0;

            // 🔹 Передаємо всі категорії для дерева
            ViewBag.Categories = _context.Categories.ToList();

            // 🔧 Перенаправлення для "Смартфони"
            if (category == "Смартфони")
                category = "Смартфони і гаджети";

            // 🔍 Отримуємо всі товари з фільтрацією
            var products = _repo.GetAll(search, category, sortOrder);

            // 🔹 Групування по верхній категорії
            var grouped = products
                .Where(p => p.Category != null)
                .GroupBy(p => p.Category.ParentId == null ? p.Category.Name : p.Category.Parent!.Name)
                .ToList();

            ViewBag.GroupedProducts = grouped;
            ViewBag.SelectedCategory = category;
            ViewBag.SearchQuery = search;
            ViewBag.SortOrder = sortOrder;

            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = _repo.GetById(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        public IActionResult Manage()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return Unauthorized();

            var products = _repo.GetAll(null, null, null);
            return View(products);
        }

        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return Unauthorized();

            ViewBag.Categories = _context.Categories.ToList();
            return View(new Product());
        }

        [HttpPost]
        public IActionResult Create(Product model)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return Unauthorized();

            if (string.IsNullOrWhiteSpace(model.Name) || model.Price <= 0)
            {
                ViewBag.Error = "Заповніть всі поля правильно";
                ViewBag.Categories = _context.Categories.ToList();
                return View(model);
            }

            _repo.Add(model);
            return RedirectToAction("Manage");
        }
    }
}