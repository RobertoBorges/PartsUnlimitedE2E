using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PartsUnlimitedWebsite.Models
{
    public class Order
    {
        [BindNever]
        [ScaffoldColumn(false)]
        public int OrderId { get; set; }

        [BindNever]
        [ScaffoldColumn(false)]
        public DateTime OrderDate { get; set; }

        [BindNever]
        [Required]
        [ScaffoldColumn(false)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Name")]
        [StringLength(160)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(70, MinimumLength = 3)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        public string State { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Postal Code")]
        [StringLength(10, MinimumLength = 5)]
        public string PostalCode { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        public string Country { get; set; } = string.Empty;

        [Required]
        [StringLength(24)]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Email Address")]
        [RegularExpression(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}",
            ErrorMessage = "Email is is not valid.")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;

        [BindNever]
        [ScaffoldColumn(false)]
        public decimal Total { get; set; }

        [BindNever]
        public List<OrderDetail>? OrderDetails { get; set; }
    }
}