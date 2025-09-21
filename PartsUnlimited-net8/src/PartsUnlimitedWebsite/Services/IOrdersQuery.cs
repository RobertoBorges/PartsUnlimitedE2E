using PartsUnlimitedWebsite.Models;
using PartsUnlimitedWebsite.ViewModels;

namespace PartsUnlimitedWebsite.Services
{
    public interface IOrdersQuery
    {
        Task<Order?> FindOrderAsync(int id);
        Task<OrdersModel> IndexHelperAsync(string username, DateTime? start, DateTime? end, string? invalidOrderSearch, bool isAdminSearch);
    }
}