using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PartsUnlimitedWebsite.Models;
using PartsUnlimitedWebsite.Repositories;

namespace PartsUnlimitedWebsite.Controllers
{
    [AllowAnonymous]
    public class ShoppingCartController : Controller
    {
        private readonly IRepository<Product> _productRepository;
        private readonly ShoppingCart _shoppingCart;

        public ShoppingCartController(IRepository<Product> productRepository, ShoppingCart shoppingCart)
        {
            _productRepository = productRepository;
            _shoppingCart = shoppingCart;
        }

        public async Task<IActionResult> Index()
        {
            var cartItems = await _shoppingCart.GetCartItems();
            return View(cartItems);
        }

        public async Task<IActionResult> AddToCart(int id, int quantity = 1)
        {
            var product = await _productRepository.GetByIdAsync(id);
            
            if (product == null)
            {
                return NotFound();
            }

            if (quantity < 1)
            {
                quantity = 1;
            }

            for (int i = 0; i < quantity; i++)
            {
                await _shoppingCart.AddToCart(product);
            }
            
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> RemoveFromCart(int id)
        {
            await _shoppingCart.RemoveFromCart(id);
            return RedirectToAction("Index");
        }
    }
}