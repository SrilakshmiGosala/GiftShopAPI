using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace GiftShopAPI.Models
{
    public class GiftShopContext:DbContext
    {
        public GiftShopContext(DbContextOptions<GiftShopContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; } 
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
    }
}
