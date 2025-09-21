using Microsoft.EntityFrameworkCore;
using PartsUnlimitedWebsite.Data;
using PartsUnlimitedWebsite.Data.EntityFramework;
using PartsUnlimitedWebsite.Models;

namespace PartsUnlimitedWebsite.Services
{
    public class ProductSearchService : IProductSearchService
    {
        private readonly IPartsUnlimitedContext _context;

        public ProductSearchService(IPartsUnlimitedContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> SearchAsync(string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return new List<Product>();
                }

                var cleanQuery = Depluralize(query);

                var products = await _context.Products
                    .Where(p => p.Title.ToLower().Contains(cleanQuery) || 
                               p.Category.Name.ToLower().Contains(cleanQuery))
                    .Include(p => p.Category)
                    .ToListAsync();

                return products;
            }
            catch
            {
                return new List<Product>();
            }
        }

        private string Depluralize(string query)
        {
            query = query.ToLowerInvariant().Trim();

            if (query.EndsWith("ies"))
            {
                query = query.Substring(0, query.Length - 3) + "y";
            }
            else if (query.EndsWith("es"))
            {
                query = query.Substring(0, query.Length - 2);
            }
            else if (query.EndsWith("s") && query.Length > 1)
            {
                query = query.Substring(0, query.Length - 1);
            }

            return query;
        }
    }
}