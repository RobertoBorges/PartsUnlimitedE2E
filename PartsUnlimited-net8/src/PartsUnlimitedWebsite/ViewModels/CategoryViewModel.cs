using PartsUnlimitedWebsite.Models;

namespace PartsUnlimitedWebsite.ViewModels
{
    public class CategoryViewModel
    {
        public Category Category { get; set; } = default!;
        public IEnumerable<Product> Products { get; set; } = new List<Product>();
    }
}