using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using wawapi.ViewModels;
using WawApi.ViewModels;
using System.Security.Claims;

namespace WawApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public CartController(AppDBcontext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                throw new UnauthorizedAccessException("User ID not found in token");
            return userIdClaim.Value;
        }

        private string GetFirstImage(string images)
        {
            if (string.IsNullOrEmpty(images))
                return null;
            var imageArray = images.Split(',');
            return imageArray.Length > 0 ? imageArray[0] : null;
        }

        [HttpPost("add")]
        public async Task<ActionResult<CartItemResponse>> AddToCart(AddToCartRequest request)
        {
            var userId = GetUserId();
            var product = await _context.Products.FindAsync(request.ProductId);
            
            if (product == null)
                return NotFound("Product not found");

            if (product.StockQuantity < request.Quantity)
                return BadRequest("Not enough stock available");

            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.ProductId == request.ProductId && c.OrderId == 0 && c.UserId == userId.ToString());

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += request.Quantity;
                _context.CartItems.Update(existingCartItem);
            }
            else
            {
                existingCartItem = new CartItem
                {
                    ProductId = request.ProductId,
                    StoreId = product.SellerId,
                    Quantity = request.Quantity,
                    OrderId = 0,
                    Price = product.DiscountedPrice > 0 ? product.DiscountedPrice : product.Price,
                    UserId = userId.ToString()
                };
                _context.CartItems.Add(existingCartItem);
            }

            await _context.SaveChangesAsync();

            return Ok(new CartItemResponse
            {
                Id = existingCartItem.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                ProductImage = GetFirstImage(product.Images),
                Price = existingCartItem.Price ?? 0,
                Quantity = existingCartItem.Quantity,
                TotalPrice = (existingCartItem.Price ?? 0) * existingCartItem.Quantity
            });
        }

        [HttpGet]
        public async Task<ActionResult<CartResponse>> GetCart()
        {
            var userId = GetUserId();
            
            // Get cart items
            var cartItems = await _context.CartItems
                .Where(c => c.OrderId == 0 && c.UserId == userId.ToString())
                .ToListAsync();

            // Get associated products
            var productIds = cartItems.Select(c => c.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p);

            var cartItemResponses = cartItems.Select(cart =>
            {
                var product = products[cart.ProductId];
                return new CartItemResponse
                {
                    Id = cart.Id,
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductImage = GetFirstImage(product.Images),
                    Price = cart.Price ?? (product.DiscountedPrice > 0 ? product.DiscountedPrice : product.Price),
                    Quantity = cart.Quantity,
                    TotalPrice = (cart.Price ?? (product.DiscountedPrice > 0 ? product.DiscountedPrice : product.Price)) * cart.Quantity
                };
            }).ToList();

            // Get recommended products based on cart items' categories
            var categoryIds = products.Values
                .Select(p => p.CategoryId)
                .Distinct()
                .ToList();

            var recommendedProducts = await _context.Products
                .Where(p => categoryIds.Contains(p.CategoryId) && !productIds.Contains(p.Id))
                .OrderByDescending(p => p.Rating)
                .Take(5)
                .ToListAsync();
            
            // Process images after the query
          

            return Ok(new CartResponse
            {
                Items = cartItemResponses,
                TotalAmount = cartItemResponses.Sum(i => i.TotalPrice),
                RecommendedProducts = recommendedProducts
            });
        }

        [HttpPut("update")]
        public async Task<ActionResult<CartItemResponse>> UpdateCart(UpdateCartRequest request)
        {
            var userId = GetUserId();
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == request.CartItemId && c.OrderId == 0 && c.UserId == userId.ToString());

            if (cartItem == null)
                return NotFound("Cart item not found");

            if (request.Quantity <= 0)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
                return Ok();
            }

            var product = await _context.Products.FindAsync(cartItem.ProductId);
            if (product == null)
                return NotFound("Product not found");

            if (product.StockQuantity < request.Quantity)
                return BadRequest("Not enough stock available");

            cartItem.Quantity = request.Quantity;
            cartItem.OrderId = 0;
            _context.CartItems.Update(cartItem);
            await _context.SaveChangesAsync();

            return Ok(new CartItemResponse
            {
                Id = cartItem.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                ProductImage = GetFirstImage(product.Images),
                Price = cartItem.Price ?? (product.DiscountedPrice > 0 ? product.DiscountedPrice : product.Price),
                Quantity = cartItem.Quantity,
                TotalPrice = (cartItem.Price ?? (product.DiscountedPrice > 0 ? product.DiscountedPrice : product.Price)) * cartItem.Quantity
            });
        }

        [HttpDelete("{cartItemId}")]
        public async Task<ActionResult> RemoveFromCart(int cartItemId)
        {
            var userId = GetUserId();
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == cartItemId && c.OrderId == 0 && c.UserId == userId.ToString());

            if (cartItem == null)
                return NotFound("Cart item not found");

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
} 