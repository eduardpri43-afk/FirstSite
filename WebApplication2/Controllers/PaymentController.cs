using Microsoft.AspNetCore.Mvc;
using FirstSite.Data;
using FirstSite.Models;

namespace FirstSite.Controllers
{
    public class PaymentController : Controller
    {
        private readonly FirstSiteContext _context;

        public PaymentController(FirstSiteContext context)
        {
            _context = context;
        }

       
        public IActionResult Index(int orderId)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
                return NotFound();

            ViewBag.OrderId = order.Id;
            ViewBag.Total = order.TotalPrice;
            return View();
        }

        // POST: /Payment/Confirm
        [HttpPost]
        public IActionResult Confirm(int orderId, string cardNumber, string cardHolder, string expiry, string cvv)
        {
            if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length < 8)
            {
                ViewBag.Error = "Номер картки має містити щонайменше 8 цифр";
                ViewBag.OrderId = orderId;
                return View("Index");
            }

            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
                return NotFound();

            // Маскуємо картку: перші 4 і останні 4 цифри
            string masked = $"{cardNumber.Substring(0, 4)} **** **** {cardNumber.Substring(cardNumber.Length - 4)}";

            order.IsPaid = true;
            order.MaskedCard = masked;

            _context.SaveChanges();

            TempData["Success"] = $"Оплата замовлення №{orderId} успішна!";
            return RedirectToAction("Details", "UserOrders", new { id = orderId });
        }
    }
}