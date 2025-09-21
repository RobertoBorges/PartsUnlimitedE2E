using Microsoft.EntityFrameworkCore;
using PartsUnlimitedWebsite.Data.EntityFramework;
using PartsUnlimitedWebsite.Models;
using PartsUnlimitedWebsite.ViewModels;

namespace PartsUnlimitedWebsite.Services
{
    public class OrdersQuery : IOrdersQuery
    {
        private readonly IPartsUnlimitedContext _db;

        public OrdersQuery(IPartsUnlimitedContext context)
        {
            _db = context;
        }

        public async Task<OrdersModel> IndexHelperAsync(string username, DateTime? start, DateTime? end, string? invalidOrderSearch, bool isAdminSearch)
        {
            // The datetime submitted is only expected to have a resolution of a day, so we remove
            // the time of day from start and end. We add a day for queryEnd to ensure the date
            // includes the whole day requested
            var queryStart = (start ?? DateTime.Now).Date;
            var queryEnd = (end ?? DateTime.Now).Date.AddDays(1).AddSeconds(-1);

            var results = await GetOrderQuery(username, queryStart, queryEnd).ToListAsync();

            await FillOrderDetails(results);

            return new OrdersModel(results, username, queryStart, queryEnd, invalidOrderSearch, isAdminSearch);
        }

        private IQueryable<Order> GetOrderQuery(string username, DateTime start, DateTime end)
        {
            if (string.IsNullOrEmpty(username))
            {
                return _db.Orders
                    .Where(o => o.OrderDate < end && o.OrderDate >= start)
                    .OrderByDescending(o => o.OrderDate);
            }
            else
            {
                return _db.Orders
                    .Where(o => o.OrderDate < end && o.OrderDate >= start && o.Username == username)
                    .OrderByDescending(o => o.OrderDate);
            }
        }

        public async Task<Order?> FindOrderAsync(int id)
        {
            var order = await _db.Orders
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order != null)
            {
                await FillOrderDetails(new[] { order });
            }

            return order;
        }

        private async Task FillOrderDetails(IEnumerable<Order> orders)
        {
            foreach (var order in orders.Where(o => o != null))
            {
                order.OrderDetails = await _db.OrderDetails
                    .Where(od => od.OrderId == order.OrderId)
                    .Include(od => od.Product)
                    .ToListAsync();
            }
        }
    }
}