using PartsUnlimitedWebsite.Models;

namespace PartsUnlimitedWebsite.Services
{
    public interface IProductSearchService
    {
        Task<IEnumerable<Product>> SearchAsync(string query);
    }
}