using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PartsUnlimitedWebsite.Models;
using PartsUnlimitedWebsite.Data.EntityFramework;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace PartsUnlimitedWebsite.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IPartsUnlimitedContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(IPartsUnlimitedContext context, UserManager<ApplicationUser> userManager)
        {
            _db = context;
            _userManager = userManager;
        }

        //
        // GET: /Checkout/AddressAndPayment
        public IActionResult AddressAndPayment()
        {
            var order = new Order
            {
                Username = User.Identity?.Name ?? string.Empty,
                OrderDate = DateTime.Now
            };
            
            return View(order);
        }

        //
        // POST: /Checkout/AddressAndPayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddressAndPayment(Order order, string? promoCode)
        {
            var formCollection = await Request.ReadFormAsync();

            try
            {
                if (string.Equals(formCollection["PromoCode"].FirstOrDefault(), "FREE", StringComparison.OrdinalIgnoreCase) == false)
                {
                    return View(order);
                }
                else
                {
                    order.Username = User.Identity?.Name ?? string.Empty;
                    order.OrderDate = DateTime.Now;

                    // Save Order
                    await _db.Orders.AddAsync(order);
                    await _db.SaveChangesAsync();

                    // Process the order
                    var cart = ShoppingCart.GetCart(_db, HttpContext);
                    int orderId = await cart.CreateOrder(order);

                    return RedirectToAction("Complete", new { id = orderId });
                }
            }
            catch
            {
                // Invalid - redisplay with errors
                return View(order);
            }
        }

        //
        // GET: /Checkout/Complete
        public async Task<IActionResult> Complete(int id)
        {
            // Validate customer owns this order
            bool isValid = await _db.Orders.AnyAsync(
                o => o.OrderId == id &&
                o.Username == User.Identity!.Name);

            if (isValid)
            {
                var order = await _db.Orders.FindAsync(id);
                return View(order);
            }
            else
            {
                return View("Error");
            }
        }
    }
}