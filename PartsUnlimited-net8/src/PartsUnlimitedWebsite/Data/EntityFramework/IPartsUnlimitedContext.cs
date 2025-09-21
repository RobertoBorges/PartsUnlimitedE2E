using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using PartsUnlimitedWebsite.Models;

namespace PartsUnlimitedWebsite.Data.EntityFramework
{
    public interface IPartsUnlimitedContext : IDisposable
    {
        DbSet<CartItem> CartItems { get; }
        DbSet<Category> Categories { get; }
        DbSet<OrderDetail> OrderDetails { get; }
        DbSet<Order> Orders { get; }
        DbSet<Product> Products { get; }
        DbSet<ApplicationUser> Users { get; }
        DbSet<Raincheck> RainChecks { get; }
        DbSet<Store> Stores { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        EntityEntry Entry(object entity);
    }
}