using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartsUnlimitedWebsite.Data.EntityFramework;
using PartsUnlimitedWebsite.Models;
using PartsUnlimitedWebsite.Repositories;

namespace PartsUnlimitedWebsite.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly ShoppingCart _shoppingCart;

    public HomeController(
        ILogger<HomeController> logger,
        IRepository<Product> productRepository,
        IRepository<Category> categoryRepository,
        ShoppingCart shoppingCart)
    {
        _logger = logger;
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _shoppingCart = shoppingCart;
    }

    public async Task<IActionResult> Index()
    {
        // Get featured or top products for the home page
        var featuredProducts = await _productRepository.Query()
            .OrderByDescending(p => p.Created)
            .Take(6)
            .ToListAsync();
        
        return View(featuredProducts);
    }

    public async Task<IActionResult> Shop()
    {
        var products = await _productRepository.GetAllAsync();
        return View(products);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
