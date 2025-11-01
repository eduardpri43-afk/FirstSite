using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FirstSite.Models;
using FirstSite.Data;

namespace FirstSite.Controllers
{
    public class UserController : Controller
    {
        private readonly FirstSiteContext _context;

        public UserController(FirstSiteContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View(new User());
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
            {
                ViewBag.Error = "Email і пароль обов’язкові";
                return View(model);
            }

            var existingUser = _context.Users.FirstOrDefault(u => u.Email == model.Email);
            if (existingUser != null)
            {
                ViewBag.Error = "Користувач з таким email вже існує";
                return View(model);
            }

            model.Role = "User";

            _context.Users.Add(model);
            _context.SaveChanges();

            HttpContext.Session.SetInt32("UserId", model.Id);
            HttpContext.Session.SetString("UserName", model.Name ?? "Користувач");
            HttpContext.Session.SetString("UserRole", model.Role);

            TempData["Welcome"] = $"👋 Вітаємо, {model.Name}! Ви успішно зареєструвались.";

            if (TempData["RedirectAfterLogin"]?.ToString() == "Cart")
                return RedirectToAction("Index", "Cart");

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Login()
        {
            return View(new User());
        }

        [HttpPost]
        public IActionResult Login(User model)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Email == model.Email && u.Password == model.Password);

            if (user == null)
            {
                ViewBag.Error = "Невірний email або пароль";
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Name ?? "Користувач");
            HttpContext.Session.SetString("UserRole", user.Role);

            TempData["Welcome"] = $"👋 Вітаємо, {user.Name}! Ви успішно увійшли.";

            if (TempData["RedirectAfterLogin"]?.ToString() == "Cart")
                return RedirectToAction("Index", "Cart");

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}