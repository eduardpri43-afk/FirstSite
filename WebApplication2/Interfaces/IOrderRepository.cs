using FirstSite.Models;

namespace FirstSite.Interfaces
{
    public interface IOrderRepository
    {
        IEnumerable<Order> GetOrdersByUser(int userId);
        Order? GetById(int id);
        void Create(Order order);
    }
}