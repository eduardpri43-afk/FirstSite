using FirstSite.Data;
using FirstSite.Interfaces;
using FirstSite.Repositories;

namespace FirstSite.Factories
{
    public class RepositoryFactory : IRepositoryFactory
    {
        private readonly FirstSiteContext _context;

        public RepositoryFactory(FirstSiteContext context)
        {
            _context = context;
        }

        public IProductRepository CreateProductRepository() => new ProductRepository(_context);
        public IOrderRepository CreateOrderRepository() => new OrderRepository(_context);
    }
}