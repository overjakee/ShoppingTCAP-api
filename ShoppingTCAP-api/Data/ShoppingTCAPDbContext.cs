using Microsoft.EntityFrameworkCore;
using ShoppingTCAP_api.Models;

namespace ShoppingTCAP_api.Data
{
    public class ShoppingTCAPDbContext : DbContext
    {
        public ShoppingTCAPDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductStock> ProductStocks { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Apple", Price = 10.5m, Unit = "ชิ้น" },
                new Product { Id = 2, Name = "Banana", Price = 5.0m, Unit = "ชิ้น" },
                new Product { Id = 3, Name = "Orange", Price = 8.0m, Unit = "ชิ้น" }
            );

            modelBuilder.Entity<ProductStock>().HasData(
                new ProductStock { Id = 1, ProductId = 1, Quantity = 100, Status = "Available" },
                new ProductStock { Id = 2, ProductId = 2, Quantity = 50, Status = "Available" },
                new ProductStock { Id = 3, ProductId = 3, Quantity = 0, Status = "OutOfStock" }
            );

            modelBuilder.Entity<CartItem>().HasData(
                new CartItem { Id = 1, ProductId = 2, Quantity = 2, Price = 5.0m }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
