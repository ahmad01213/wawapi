using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using WawApi.ViewModels;
using System.Security.Claims;
using wawapi.Models;

namespace WawApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public OrderController(AppDBcontext context)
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

        [HttpGet]
        public async Task<ActionResult<OrdersPageResponse>> GetOrders([FromQuery] GetOrdersRequest request)
        {
            var userId = GetUserId();

            // Build query
            var query = _context.Orders.Where(o => o.UserId == userId);

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.Status))
                query = query.Where(o => o.Status == request.Status);

            if (!string.IsNullOrWhiteSpace(request.PaymentMethod))
                query = query.Where(o => o.PaymentMethod == request.PaymentMethod);

            if (request.FromDate.HasValue)
                query = query.Where(o => o.CreatedAt >= request.FromDate.Value);

            if (request.ToDate.HasValue)
                query = query.Where(o => o.CreatedAt <= request.ToDate.Value);

            // Apply sorting
            query = request.SortBy?.ToLower() switch
            {
                "date_asc" => query.OrderBy(o => o.CreatedAt),
                "amount_desc" => query.OrderByDescending(o => o.TotalAmount),
                "amount_asc" => query.OrderBy(o => o.TotalAmount),
                _ => query.OrderByDescending(o => o.CreatedAt) // default is date_desc
            };

            // Get total count for pagination
            var totalOrders = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalOrders / (double)request.PageSize);

            // Apply pagination
            var orders = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            // Get related data
            var addressIds = orders.Select(o => o.AddressId).Distinct().ToList();
            var addresses = await _context.Addresses
                .Where(a => addressIds.Contains(a.Id))
                .ToDictionaryAsync(a => a.Id, a => a);

            var orderIds = orders.Select(o => o.Id).ToList();
            var orderItems = await _context.CartItems
                .Where(c => orderIds.Contains(c.OrderId ?? 0))
                .ToListAsync();

            var productIds = orderItems.Select(i => i.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p);

            // Build response
            var orderResponses = orders.Select(order =>
            {
                var items = orderItems
                    .Where(i => i.OrderId == order.Id)
                    .Select(item =>
                    {
                        var product = products[item.ProductId];
                        return new OrderItemResponse
                        {
                            Id = item.Id,
                            ProductId = item.ProductId,
                            ProductName = product.Name,
                            ProductImage = GetFirstImage(product.Images),
                            Quantity = item.Quantity,
                            Price = item.Price ?? (product.DiscountedPrice > 0 ? product.DiscountedPrice : product.Price),
                            TotalPrice = (item.Price ?? (product.DiscountedPrice > 0 ? product.DiscountedPrice : product.Price)) * item.Quantity
                        };
                    })
                    .ToList();

                var address = addresses[order.AddressId];

                return new OrderResponse
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    Status = order.Status,
                    TotalAmount = order.TotalAmount,
                    PaymentMethod = order.PaymentMethod,
                    Note = order.Note,
                    DeliveryCost = order.DeliveryCost,
                    Tax = order.Tax,
                    CreatedAt = order.CreatedAt,
                    DeliveryAddress = new AddressResponse
                    {
                        Id = address.Id,
                        Name = address.Name,
                        Latitude = address.Latitude,
                        Longitude = address.Longitude
                    },
                    Items = items
                };
            }).ToList();

            return Ok(new OrdersPageResponse
            {
                Orders = orderResponses,
                TotalOrders = totalOrders,
                CurrentPage = request.Page,
                TotalPages = totalPages
            });
        }

        [HttpPost("submit")]
        public async Task<ActionResult<OrderResponse>> SubmitOrder([FromForm]SubmitOrderRequest request)
        {
            var userId = GetUserId();

            // Get user's cart items
            var cartItems = await _context.CartItems
                .Where(c => c.UserId == userId && c.OrderId == 0)
                .ToListAsync();

            if (!cartItems.Any())
                return BadRequest("Cart is empty");

            // Verify delivery address
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == request.AddressId && a.UserId == userId);

            if (address == null)
                return BadRequest("Invalid delivery address");

            // Verify products and stock
            var productIds = cartItems.Select(c => c.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p);

            foreach (var item in cartItems)
            {
                if (!products.ContainsKey(item.ProductId))
                    return BadRequest($"Product with ID {item.ProductId} not found");

                var product = products[item.ProductId];
                if (product.StockQuantity < item.Quantity)
                    return BadRequest($"Insufficient stock for product {product.Name}");
            }

            var orders = new List<Order>();
            var orderResponses = new List<OrderResponse>();

            // Create separate order for each cart item
            foreach (var item in cartItems)
            {
                var product = products[item.ProductId];
                var itemPrice = item.Price ?? (product.DiscountedPrice > 0 ? product.DiscountedPrice : product.Price);
                var totalAmount = itemPrice * item.Quantity;

                // Create new order for this item
                var order = new Order
                {
                    UserId = userId,
                    StoreId = product.SellerId,
                    OrderNumber = await GenerateOrderNumber(),
                    Status = "pending",
                    PaymentMethod = request.PaymentMethod,
                    Note = request.Note,
                    AddressId = request.AddressId,
                    DriverId = "-",
                    TotalAmount = totalAmount,
                    DeliveryCost = 10.00, // You might want to calculate this based on distance
                    Tax = totalAmount * 0.10, // 10% tax, adjust as needed
                    CreatedAt = DateTime.UtcNow
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Update product stock
                product.StockQuantity -= item.Quantity;
                _context.Products.Update(product);

                // Update cart item with order ID
                item.OrderId = order.Id;
                item.Status = "pending";
                _context.CartItems.Update(item);

                // Create order response
                var orderResponse = new OrderResponse
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    Status = order.Status,
                    TotalAmount = order.TotalAmount,
                    PaymentMethod = order.PaymentMethod,
                    Note = order.Note,
                    DeliveryCost = order.DeliveryCost,
                    Tax = order.Tax,
                    CreatedAt = order.CreatedAt,
                    DeliveryAddress = new AddressResponse
                    {
                        Id = address.Id,
                        Name = address.Name,
                        Latitude = address.Latitude,
                        Longitude = address.Longitude
                    },
                    Items = new List<OrderItemResponse>
                    {
                        new OrderItemResponse
                        {
                            Id = item.Id,
                            ProductId = item.ProductId,
                            ProductName = product.Name,
                            ProductImage = GetFirstImage(product.Images),
                            Quantity = item.Quantity,
                            Price = itemPrice,
                            TotalPrice = itemPrice * item.Quantity
                        }
                    }
                };

                orders.Add(order);
                orderResponses.Add(orderResponse);
            }

            await _context.SaveChangesAsync();

            // Return the first order response to maintain compatibility
            return Ok(orderResponses.First());
        }

        private async Task<string> GenerateOrderNumber()
        {
            var date = DateTime.UtcNow.ToString("yyyyMMdd");
            var lastOrder = await _context.Orders
                .Where(o => o.OrderNumber.StartsWith($"ORD-{date}"))
                .OrderByDescending(o => o.OrderNumber)
                .FirstOrDefaultAsync();

            int sequence = 1;
            if (lastOrder != null)
            {
                var lastSequence = int.Parse(lastOrder.OrderNumber.Split('-').Last());
                sequence = lastSequence + 1;
            }

            return $"ORD-{date}-{sequence:D4}";
        }

        private decimal CalculateDeliveryCost(CartItem cartItem)
        {
            // Implement your delivery cost calculation logic here
            // This is a simplified example
            return 5.0m; // Fixed delivery cost per order
        }
    }
} 