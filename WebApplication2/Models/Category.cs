using FirstSite.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }

    public int? ParentId { get; set; } // 🔹 null — верхній рівень
    public Category? Parent { get; set; }
    public List<Category> Children { get; set; } = new();

    public List<Product> Products { get; set; } = new();
}
