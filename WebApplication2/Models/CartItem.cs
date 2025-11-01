using FirstSite.Models;

namespace FirstSite.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int CartId { get; set; }
        public Cart Cart { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int Quantity { get; set; }
    }
}