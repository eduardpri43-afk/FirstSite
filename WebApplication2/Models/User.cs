namespace FirstSite.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty; 

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public string Role { get; set; } = "User";
      
    }
}