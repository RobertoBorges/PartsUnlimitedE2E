using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PartsUnlimitedWebsite.Models;

namespace PartsUnlimitedWebsite.Data.EntityFramework
{
    public class PartsUnlimitedContext : IdentityDbContext<ApplicationUser>, IPartsUnlimitedContext
    {
        public PartsUnlimitedContext(DbContextOptions<PartsUnlimitedContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = default!;
        public DbSet<Order> Orders { get; set; } = default!;
        public DbSet<Category> Categories { get; set; } = default!;
        public DbSet<CartItem> CartItems { get; set; } = default!;
        public DbSet<OrderDetail> OrderDetails { get; set; } = default!;
        public DbSet<Raincheck> RainChecks { get; set; } = default!;
        public DbSet<Store> Stores { get; set; } = default!;
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Define keys
            modelBuilder.Entity<Product>().HasKey(a => a.ProductId);
            modelBuilder.Entity<Order>().HasKey(o => o.OrderId);
            modelBuilder.Entity<Category>().HasKey(g => g.CategoryId);
            modelBuilder.Entity<CartItem>().HasKey(c => c.CartItemId);
            modelBuilder.Entity<OrderDetail>().HasKey(o => o.OrderDetailId);
            modelBuilder.Entity<Raincheck>().HasKey(o => o.RaincheckId);
            modelBuilder.Entity<Store>().HasKey(o => o.StoreId);
            
            // Configure decimal precision
            modelBuilder.Entity<Order>()
                .Property(o => o.Total)
                .HasPrecision(18, 2);
                
            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.UnitPrice)
                .HasPrecision(18, 2);
                
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);
                
            modelBuilder.Entity<Product>()
                .Property(p => p.SalePrice)
                .HasPrecision(18, 2);
            
            base.OnModelCreating(modelBuilder);
        }
    }
}