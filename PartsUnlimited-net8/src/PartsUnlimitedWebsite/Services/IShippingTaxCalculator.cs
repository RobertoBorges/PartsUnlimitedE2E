using PartsUnlimitedWebsite.Models;

namespace PartsUnlimitedWebsite.Services
{
    public interface IShippingTaxCalculator
    {
        OrderCostSummary CalculateCost(List<OrderDetail> orderDetails, string postalCode);
    }
}