using Microsoft.EntityFrameworkCore;
using StripeWebApp.Models;

namespace StripeWebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Item> Items { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Item>().HasData(
                new Item { Id = 1, Name = "T-Shirt", ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400", PriceId = "price_1TKcVDDlyb8LCbKlDLRKEh3A" },
                new Item { Id = 2, Name = "Hoodie", ImageUrl = "https://images.unsplash.com/photo-1556821840-3a63f95609a7?w=400", PriceId = "price_1TKcVDDlyb8LCbKlDLRKEh3A" },
                new Item { Id = 3, Name = "Cap", ImageUrl = "https://images.unsplash.com/photo-1588850561407-ed78c334e67a?w=400", PriceId = "price_1TKcVDDlyb8LCbKlDLRKEh3A" },
                new Item { Id = 4, Name = "Sneakers", ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400", PriceId = "price_1TKcVDDlyb8LCbKlDLRKEh3A" }
            );
        }
    }
}
