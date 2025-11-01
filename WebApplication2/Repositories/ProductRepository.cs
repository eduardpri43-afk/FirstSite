using FirstSite.Data;
using FirstSite.Interfaces;
using FirstSite.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstSite.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly FirstSiteContext _context;

        public ProductRepository(FirstSiteContext context)
        {
            _context = context;
        }

        public List<Product> GetAll(string? search, string? category, string? sortOrder)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .ThenInclude(c => c.Parent)
                .AsQueryable();

            // 🔍 Пошук
            if (!string.IsNullOrWhiteSpace(search))
            {
                var trimmedSearch = search.Trim().ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(trimmedSearch) ||
                    p.Description.ToLower().Contains(trimmedSearch));
            }

            // 📂 Фільтрація по категорії (включає саму + дочірні)
            if (!string.IsNullOrWhiteSpace(category))
            {
                var trimmedCategory = category.Trim().ToLower();

                // ⛔ Завантажуємо всі категорії в пам’ять
                var allCategories = _context.Categories
                    .Include(c => c.Children)
                    .ToList();

                // 🔍 Знаходимо потрібну категорію
                var selectedCategory = allCategories
                    .FirstOrDefault(c => c.Name.Trim().ToLower() == trimmedCategory);

                if (selectedCategory != null)
                {
                    var categoryIds = new List<int> { selectedCategory.Id };

                    // 🔹 Якщо є дочірні — додаємо їх
                    if (selectedCategory.Children != null && selectedCategory.Children.Any())
                    {
                        categoryIds.AddRange(selectedCategory.Children.Select(c => c.Id));
                    }

                    // 🔍 Фільтруємо товари
                    query = query.Where(p => categoryIds.Contains(p.CategoryId));
                }
                else
                {
                    return new List<Product>(); // ❌ Категорія не знайдена
                }
            }

            // ↕️ Сортування
            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderBy(p => p.Name)
            };

            return query.ToList();
        }

        public Product? GetById(int id)
        {
            return _context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);
        }

        public void Add(Product product)
        {
            product.CreatedAt = DateTime.Now;
            _context.Products.Add(product);
            _context.SaveChanges();
        }
    }
}