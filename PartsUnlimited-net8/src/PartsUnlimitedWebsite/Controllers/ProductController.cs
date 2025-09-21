using Microsoft.AspNetCore.Mvc;
using PartsUnlimitedWebsite.Models;
using PartsUnlimitedWebsite.Repositories;

namespace PartsUnlimitedWebsite.Controllers
{
    public class ProductController : Controller
    {
        private readonly ILogger<ProductController> _logger;
        private readonly IRepository<Product> _productRepository;

        public ProductController(
            ILogger<ProductController> logger,
            IRepository<Product> productRepository)
        {
            _logger = logger;
            _productRepository = productRepository;
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}