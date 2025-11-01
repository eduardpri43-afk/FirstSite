using FirstSite.Models;

namespace FirstSite.Interfaces
{
    public interface IProductRepository
    {
        List<Product> GetAll(string? search, string? category, string? sortOrder);
        Product? GetById(int id);
        void Add(Product product);
    }
}