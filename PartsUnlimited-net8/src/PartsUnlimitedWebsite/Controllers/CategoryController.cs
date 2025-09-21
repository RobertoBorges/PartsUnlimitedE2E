using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PartsUnlimitedWebsite.Models;
using PartsUnlimitedWebsite.Repositories;
using PartsUnlimitedWebsite.ViewModels;

namespace PartsUnlimitedWebsite.Controllers;

[AllowAnonymous]
public class CategoryController : Controller
{
    private readonly ILogger<CategoryController> _logger;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IMemoryCache _cache;

    public CategoryController(
        ILogger<CategoryController> logger,
        IRepository<Product> productRepository,
        IRepository<Category> categoryRepository,
        IMemoryCache cache)
    {
        _logger = logger;
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _cache = cache;
    }

    // GET: /Category/
    public async Task<IActionResult> Index()
    {
        var cacheKey = "categories_all";
        if (!_cache.TryGetValue(cacheKey, out IEnumerable<Category>? categories))
        {
            categories = await _categoryRepository.GetAllAsync();
            var cacheOptions = new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(10)
            };
            _cache.Set(cacheKey, categories, cacheOptions);
        }
        
        return View(categories);
    }

    // GET: /Category/Browse/5
    public async Task<IActionResult> Browse(int id)
    {
        var cacheKey = $"category_with_products_{id}";
        CategoryViewModel? viewModel = null;

        if (!_cache.TryGetValue(cacheKey, out viewModel))
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            // Get products for this category
            var products = await _productRepository.Query()
                .Where(p => p.CategoryId == id)
                .Include(p => p.Category)
                .ToListAsync();

            viewModel = new CategoryViewModel
            {
                Category = category,
                Products = products
            };

            var cacheOptions = new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(10)
            };
            _cache.Set(cacheKey, viewModel, cacheOptions);
        }

        return View(viewModel);
    }
    
    // GET: /Category/Details/5 (alias for Browse to handle different routing patterns)
    public async Task<IActionResult> Details(int id)
    {
        return await Browse(id);
    }
}