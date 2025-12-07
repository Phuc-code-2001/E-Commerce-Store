using Microsoft.EntityFrameworkCore;
using BackEnd.Models;

namespace BackEnd.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed initial products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop", Price = 999.99m, Stock = 10, ImageUrl = "https://via.placeholder.com/200?text=Laptop" },
            new Product { Id = 2, Name = "Keyboard", Description = "Mechanical keyboard", Price = 149.99m, Stock = 50, ImageUrl = "https://via.placeholder.com/200?text=Keyboard" },
            new Product { Id = 3, Name = "Mouse", Description = "Wireless mouse", Price = 49.99m, Stock = 100, ImageUrl = "https://via.placeholder.com/200?text=Mouse" },
            new Product { Id = 4, Name = "Monitor", Description = "4K display", Price = 399.99m, Stock = 25, ImageUrl = "https://via.placeholder.com/200?text=Monitor" },
            new Product { Id = 5, Name = "Headphones", Description = "Noise-cancelling headphones", Price = 199.99m, Stock = 40, ImageUrl = "https://via.placeholder.com/200?text=Headphones" }
        );

        // Configure relationships
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
