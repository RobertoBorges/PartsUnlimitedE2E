using PartsUnlimitedWebsite.Models;

namespace PartsUnlimitedWebsite.ViewModels
{
    public class OrderDetailsViewModel
    {
        public OrderCostSummary OrderCostSummary { get; set; } = new();
        public Order? Order { get; set; }
    }
}