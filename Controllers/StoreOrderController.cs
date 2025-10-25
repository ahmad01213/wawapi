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

namespace WawApi.Controllers
{
    [ApiController]
    [Route("api/store/orders")]
    [Authorize(Roles = "store")]
    public class StoreOrderController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public StoreOrderController(AppDBcontext context)
        {
            _context = context;
        }

        private string GetStoreId()
        {
            var storeIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (storeIdClaim == null)
                throw new UnauthorizedAccessException("Store ID not found in token");
            return storeIdClaim.Value;
        }

        [HttpGet]
        public async Task<ActionResult<StoreOrdersPageResponse>> GetOrders([FromQuery] GetStoreOrdersRequest request)
        {
            var storeId = GetStoreId();

            // Get store products first
            var products = await _context.Products
                .Where(p => p.SellerId == storeId)
                .Select(p => new { p.Id, p.Name, p.Images })
                .ToListAsync();

            var productIds = products.Select(p => p.Id).ToList();

            // Get cart items for store's products
            var query = _context.CartItems
                .Where(ci => productIds.Contains(ci.ProductId) && ci.OrderId != 0);

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(ci => ci.Status == request.Status);
            }

            var cartItems = await query.ToListAsync();

            // Get related orders
            var orderIds = cartItems.Select(ci => ci.OrderId.Value).Distinct().ToList();
            var ordersQuery = _context.Orders.Where(o => orderIds.Contains(o.Id));

            // Apply date filters
            if (request.FromDate.HasValue)
            {
                ordersQuery = ordersQuery.Where(o => o.CreatedAt >= request.FromDate.Value);
            }
            if (request.ToDate.HasValue)
            {
                ordersQuery = ordersQuery.Where(o => o.CreatedAt <= request.ToDate.Value);
            }

            // Apply payment method filter
            if (!string.IsNullOrWhiteSpace(request.PaymentMethod))
            {
                ordersQuery = ordersQuery.Where(o => o.PaymentMethod == request.PaymentMethod);
            }

            // Apply sorting
            ordersQuery = request.SortBy?.ToLower() switch
            {
                "date_asc" => ordersQuery.OrderBy(o => o.CreatedAt),
                "amount_desc" => ordersQuery.OrderByDescending(o => o.TotalAmount),
                "amount_asc" => ordersQuery.OrderBy(o => o.TotalAmount),
                _ => ordersQuery.OrderByDescending(o => o.CreatedAt) // default is date_desc
            };

            // Get total count for pagination
            var totalOrders = await ordersQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalOrders / (double)request.PageSize);

            // Apply pagination
            var orders = await ordersQuery
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            // Get users for these orders
            var userIds = orders.Select(o => o.UserId).Distinct().ToList();
            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FullName })
                .ToDictionaryAsync(u => u.Id, u => u.FullName);

            // Get addresses for these orders
            var addressIds = orders.Select(o => o.AddressId).Distinct().ToList();
            var addresses = await _context.Addresses
                .Where(a => addressIds.Contains(a.Id))
                .ToDictionaryAsync(a => a.Id, a => a);

            // Create lookup dictionaries
            var productsDict = products.ToDictionary(p => p.Id, p => p);

            // Build response
            var orderResponses = orders.Select(order =>
            {
                var orderItems = cartItems
                    .Where(ci => ci.OrderId == order.Id)
                    .Select(item =>
                    {
                        var product = productsDict[item.ProductId];
                        return new StoreOrderItemDetailResponse
                        {
                            Id = item.Id,
                            ProductId = item.ProductId,
                            ProductName = product.Name,
                            ProductImage = product.Images?.Split(',').FirstOrDefault(),
                            Quantity = item.Quantity,
                            Price = item.Price ?? 0,
                            TotalPrice = (item.Price ?? 0) * item.Quantity,
                            Status = item.Status
                        };
                    })
                    .ToList();

                var address = addresses[order.AddressId];

                return new StoreOrderDetailResponse
                {
                    OrderId = order.Id,
                    OrderNumber = order.OrderNumber,
                    CustomerName = users[order.UserId],
                    Status = order.Status,
                    StoreTotalAmount = orderItems.Sum(i => i.TotalPrice),
                    PaymentMethod = order.PaymentMethod,
                    CreatedAt = order.CreatedAt,
                    DeliveryAddress = new AddressResponse
                    {
                        Id = address.Id,
                        Name = address.Name,
                        Latitude = address.Latitude,
                        Longitude = address.Longitude
                    },
                    Items = orderItems
                };
            }).ToList();

            return Ok(new StoreOrdersPageResponse
            {
                Orders = orderResponses,
                TotalOrders = totalOrders,
                CurrentPage = request.Page,
                TotalPages = totalPages
            });
        }
    }
} 