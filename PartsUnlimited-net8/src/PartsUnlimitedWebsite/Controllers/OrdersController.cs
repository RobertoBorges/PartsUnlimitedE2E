using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PartsUnlimitedWebsite.Models;
using PartsUnlimitedWebsite.Services;
using PartsUnlimitedWebsite.ViewModels;

namespace PartsUnlimitedWebsite.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly IOrdersQuery _ordersQuery;
        private readonly ITelemetryProvider _telemetry;
        private readonly IShippingTaxCalculator _shippingTaxCalc;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(
            IOrdersQuery ordersQuery, 
            ITelemetryProvider telemetryProvider,
            IShippingTaxCalculator shippingTaxCalc,
            UserManager<ApplicationUser> userManager)
        {
            _ordersQuery = ordersQuery;
            _telemetry = telemetryProvider;
            _shippingTaxCalc = shippingTaxCalc;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(DateTime? start, DateTime? end, string? invalidOrderSearch)
        {
            var username = User.Identity?.Name ?? string.Empty;

            var model = await _ordersQuery.IndexHelperAsync(username, start, end, invalidOrderSearch, false);
            
            return View(model);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                _telemetry.TrackTrace("Order/Server/NullId");
                return RedirectToAction("Index", new { invalidOrderSearch = Request.Query["id"] });
            }

            var order = await _ordersQuery.FindOrderAsync(id.Value);
            var username = User.Identity?.Name ?? string.Empty;

            // If the username isn't the same as the logged in user, return as if the order does not exist
            if (order == null || !string.Equals(order.Username, username, StringComparison.Ordinal))
            {
                _telemetry.TrackTrace("Order/Server/UsernameMismatch");
                return RedirectToAction("Index", new { invalidOrderSearch = id.ToString() });
            }

            // Capture order review event for analysis
            var eventProperties = new Dictionary<string, string>
            {
                {"Id", id.ToString()!},
                {"Username", username}
            };

            var costSummary = new OrderCostSummary
            {
                CartSubTotal = 0.ToString("C"),
                CartShipping = 0.ToString("C"),
                CartTax = 0.ToString("C"),
                CartTotal = 0.ToString("C"),
            };

            if (order.OrderDetails == null || !order.OrderDetails.Any())
            {
                _telemetry.TrackEvent("Order/Server/NullDetails", eventProperties, null);
            }
            else
            {
                var eventMeasurements = new Dictionary<string, double>
                {
                    {"LineItemCount", order.OrderDetails.Count}
                };
                _telemetry.TrackEvent("Order/Server/Details", eventProperties, eventMeasurements);

                costSummary = _shippingTaxCalc.CalculateCost(order.OrderDetails, order.PostalCode ?? string.Empty);
            }

            var viewModel = new OrderDetailsViewModel
            {
                OrderCostSummary = costSummary,
                Order = order
            };

            return View(viewModel);
        }
    }
}