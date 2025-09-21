using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PartsUnlimitedWebsite.Data.EntityFramework;
using Microsoft.AspNetCore.Http;

namespace PartsUnlimitedWebsite.Models
{
    public partial class ShoppingCart
    {
        private readonly IPartsUnlimitedContext _db;
        private string ShoppingCartId { get; set; } = string.Empty;

        public ShoppingCart(IPartsUnlimitedContext db)
        {
            _db = db;
        }

        public static ShoppingCart GetCart(IPartsUnlimitedContext db, HttpContext context)
        {
            var cart = new ShoppingCart(db);
            cart.ShoppingCartId = cart.GetCartId(context);
            return cart;
        }

        public async Task AddToCart(Product product)
        {
            // Get the matching cart and product instances
            var cartItem = await _db.CartItems
                .SingleOrDefaultAsync(c => c.CartId == ShoppingCartId && c.ProductId == product.ProductId);

            if (cartItem == null)
            {
                // Create a new cart item if no cart item exists
                cartItem = new CartItem
                {
                    ProductId = product.ProductId,
                    CartId = ShoppingCartId,
                    Count = 1,
                    DateCreated = DateTime.Now
                };

                await _db.CartItems.AddAsync(cartItem);
            }
            else
            {
                // If the item does exist in the cart, then add one to the count
                cartItem.Count++;
            }
            await _db.SaveChangesAsync();
        }

        public async Task<int> RemoveFromCart(int id)
        {
            // Get the cart
            var cartItem = await _db.CartItems
                .SingleOrDefaultAsync(cart => cart.CartId == ShoppingCartId && cart.CartItemId == id);

            int itemCount = 0;

            if (cartItem != null)
            {
                if (cartItem.Count > 1)
                {
                    cartItem.Count--;
                    itemCount = cartItem.Count;
                }
                else
                {
                    _db.CartItems.Remove(cartItem);
                }
                await _db.SaveChangesAsync();
            }

            return itemCount;
        }

        public async Task EmptyCart()
        {
            var cartItems = await _db.CartItems.Where(cart => cart.CartId == ShoppingCartId).ToListAsync();
            foreach (var item in cartItems)
            {
                _db.CartItems.Remove(item);
            }
            await _db.SaveChangesAsync();
        }

        public async Task<List<CartItem>> GetCartItems()
        {
            var cartItems = await _db.CartItems
                .Where(cart => cart.CartId == ShoppingCartId)
                .Include(c => c.Product)
                .ToListAsync();

            return cartItems;
        }

        public async Task<int> GetCount()
        {
            // Get the count of each item in the cart and sum them up
            var count = (from cartItems in _db.CartItems
                        where cartItems.CartId == ShoppingCartId
                        select (int?)cartItems.Count).Sum() ?? 0;
            
            return count;
        }

        public async Task<decimal> GetTotal()
        {
            // Multiply product price by count of that product to get 
            // the current price for each of those products in the cart
            // sum all product price totals to get the cart total
            decimal total = await _db.CartItems
                .Where(c => c.CartId == ShoppingCartId)
                .Include(c => c.Product)
                .SumAsync(c => c.Count * c.Product!.Price);

            return total;
        }

        public async Task<int> CreateOrder(Order order)
        {
            decimal orderTotal = 0;

            var cartItems = await GetCartItems();

            // Iterate over the items in the cart, adding the order details for each
            foreach (var item in cartItems)
            {
                var product = await _db.Products.SingleAsync(a => a.ProductId == item.ProductId);

                var orderDetail = new OrderDetail
                {
                    ProductId = item.ProductId,
                    OrderId = order.OrderId,
                    UnitPrice = product.Price,
                    Count = item.Count,
                };

                // Set the order total of the shopping cart
                orderTotal += (item.Count * product.Price);

                await _db.OrderDetails.AddAsync(orderDetail);
            }

            // Set the order's total to the orderTotal count
            order.Total = orderTotal;
            
            // Save the order and details
            await _db.SaveChangesAsync();

            // Empty the shopping cart
            await EmptyCart();

            // Return the OrderId as the confirmation number
            return order.OrderId;
        }

        // We're using HttpContext to allow access to cookies.
        public string GetCartId(HttpContext context)
        {
            string? cartId = null;
            
            if (context.Request.Cookies.TryGetValue("Session", out string? sessionValue))
            {
                cartId = sessionValue;
            }
            
            if (cartId == null)
            {
                //A GUID to hold the cartId. 
                cartId = Guid.NewGuid().ToString();

                // Send cart Id as a cookie to the client.
                var cookieOptions = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(7),
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax
                };
                
                context.Response.Cookies.Append("Session", cartId, cookieOptions);
            }

            return cartId;
        }
    }
}