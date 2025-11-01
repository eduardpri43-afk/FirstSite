using FirstSite.Data;
using FirstSite.Models;
using FirstSite.Interfaces;

namespace FirstSite.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly FirstSiteContext _context;

        public OrderRepository(FirstSiteContext context)
        {
            _context = context;
        }

        public IEnumerable<Order> GetOrdersByUser(int userId)
        {
            return _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();
        }

        public Order? GetById(int id) => _context.Orders.FirstOrDefault(o => o.Id == id);

        public void Create(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
        }
    }
}