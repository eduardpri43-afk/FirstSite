namespace FirstSite.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public decimal TotalPrice { get; set; } 

        public List<OrderItem> Items { get; set; } = new();

        public bool IsPaid { get; set; } = false;

        public string? MaskedCard { get; set; }
    }
}