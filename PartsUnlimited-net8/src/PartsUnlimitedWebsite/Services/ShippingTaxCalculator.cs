using PartsUnlimitedWebsite.Models;

namespace PartsUnlimitedWebsite.Services
{
    public class ShippingTaxCalculator : IShippingTaxCalculator
    {
        public OrderCostSummary CalculateCost(List<OrderDetail> orderDetails, string postalCode)
        {
            if (orderDetails == null || !orderDetails.Any())
            {
                return new OrderCostSummary
                {
                    CartSubTotal = 0.ToString("C"),
                    CartShipping = 0.ToString("C"),
                    CartTax = 0.ToString("C"),
                    CartTotal = 0.ToString("C")
                };
            }

            var itemsCount = orderDetails.Sum(x => x.Count);
            var subTotal = orderDetails.Sum(x => x.Count * x.UnitPrice);
            
            // Standard shipping calculation: $6.00 per item
            var shipping = itemsCount * 6.00m;
            
            // Tax calculation: 6% of subtotal + shipping
            var tax = (subTotal + shipping) * 0.06m;
            
            var total = subTotal + shipping + tax;

            return new OrderCostSummary
            {
                CartSubTotal = subTotal.ToString("C"),
                CartShipping = shipping.ToString("C"),
                CartTax = tax.ToString("C"),
                CartTotal = total.ToString("C")
            };
        }
    }
}