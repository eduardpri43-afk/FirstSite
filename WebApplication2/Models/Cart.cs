using System;
using System.Collections.Generic;

namespace FirstSite.Models
{
    public class Cart
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public List<CartItem> Items { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}