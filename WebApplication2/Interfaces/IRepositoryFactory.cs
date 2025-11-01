namespace FirstSite.Interfaces
{
    public interface IRepositoryFactory
    {
        IProductRepository CreateProductRepository();
        IOrderRepository CreateOrderRepository();
    }
}