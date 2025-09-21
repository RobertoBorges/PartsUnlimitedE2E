using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json;

namespace PartsUnlimitedWebsite.Models
{
    public class Product
    {
        [ScaffoldColumn(false)]
        public int ProductId { get; set; }

        [Required]
        [Display(Name = "Sku Number")]
        public string SkuNumber { get; set; } = string.Empty;

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public int RecommendationId { get; set; }

        [Required]
        [StringLength(160, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 500.00)]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Range(0.01, 500.00)]
        [DataType(DataType.Currency)]
        public decimal SalePrice { get; set; }

        [Display(Name = "Product Art URL")]
        [StringLength(1024)]
        public string? ProductArtUrl { get; set; }

        // ImageUrl property that returns a path to the product image
        public string? ImageUrl => !string.IsNullOrEmpty(ProductArtUrl) 
            ? $"/images/{ProductArtUrl}" 
            : null;

        // Sku property that returns SkuNumber for compatibility with views
        public string Sku => SkuNumber;

        [Required]
        public string Description { get; set; } = string.Empty;

        public virtual Category? Category { get; set; }

        public virtual List<OrderDetail>? OrderDetails { get; set; }

        [ScaffoldColumn(false)]
        [BindNever]
        [Required]
        public DateTime Created { get; set; }

        [Required]
        [Display(Name = "Product Details")]
        public string ProductDetails { get; set; } = string.Empty;

        public int Inventory { get; set; }

        public int LeadTime { get; set; }

        public Dictionary<string, string> ProductDetailList
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ProductDetails))
                {
                    return new Dictionary<string, string>();
                }
                return JsonSerializer.Deserialize<Dictionary<string, string>>(ProductDetails) ?? new Dictionary<string, string>();
            }
        }
    }
}