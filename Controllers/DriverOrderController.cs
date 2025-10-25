using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using WawApi.ViewModels;
using System.Security.Claims;
namespace WawApi.Controllers
{
    [ApiController]
    [Route("api/driver/orders")]
    [Authorize(Roles = "driver")]
    public class DriverOrderController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public DriverOrderController(AppDBcontext context)
        {
            _context = context;
        }

        private string GetDriverId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }

        [HttpGet]
        public async Task<ActionResult<DriverOrdersPageResponse>> GetOrders([FromQuery] GetDriverOrdersRequest request)
        {
            var driverId = GetDriverId();
            if (string.IsNullOrEmpty(driverId))
                return Unauthorized();

            // Base query for orders
            var query = _context.Orders
                .Where(o => (o.DriverId == "-" && o.Status == "accepted")||o.DriverId==driverId);

            // Apply search filter
           

            // Apply status filter
            if (!string.IsNullOrEmpty(request.Status))
            {
                query = query.Where(o => o.Status == request.Status);
            }

            // Apply date range filter
            if (request.FromDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt >= request.FromDate.Value);
            }
            if (request.ToDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt <= request.ToDate.Value);
            }

            // Apply sorting
            query = request.SortBy.ToLower() switch
            {
                "price" => request.SortOrder.ToLower() == "asc" 
                    ? query.OrderBy(o => o.TotalAmount)
                    : query.OrderByDescending(o => o.TotalAmount),
                "created_at" => request.SortOrder.ToLower() == "asc"
                    ? query.OrderBy(o => o.CreatedAt)
                    : query.OrderByDescending(o => o.CreatedAt),
                _ => request.SortOrder.ToLower() == "asc"
                    ? query.OrderBy(o => o.CreatedAt)
                    : query.OrderByDescending(o => o.CreatedAt)
            };

            // Get total count for pagination
            var totalOrders = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalOrders / (double)request.PageSize);

            // Get orders with pagination
            var orders = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            // Get related data
            var userIds = orders.Select(o => o.UserId).Distinct();
            var storeIds = orders.Select(o => o.StoreId).Distinct();
            var orderIds = orders.Select(o => o.Id).ToList();

            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            var stores = await _context.Users
                .Where(u => storeIds.Contains(u.Id))
                .ToListAsync();

            var cartItems = await _context.CartItems
                .Where(ci => orderIds.Contains(ci.OrderId ?? 0))
                .ToListAsync();

            var productIds = cartItems.Select(ci => ci.ProductId).Distinct();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            // Map orders to response
            var orderResponses = orders.Select(order =>
            {
                var customer = users.FirstOrDefault(u => u.Id == order.UserId);
                var store = stores.FirstOrDefault(s => s.Id == order.StoreId);
                var cartItem = cartItems.FirstOrDefault(ci => ci.OrderId == order.Id);
                var product = products.FirstOrDefault(p => p.Id == cartItem?.ProductId);

                return new DriverOrderResponse
                {
                    OrderId = order.Id.ToString(),
                    OrderNumber = order.OrderNumber,
                    Status = order.Status,
                    CreatedAt = order.CreatedAt,
                    TotalAmount = (decimal)order.TotalAmount,
                    DeliveryCost = (decimal)(order.DeliveryCost ?? 0),
                    CustomerInfo = new CustomerInfo
                    {
                        Name = customer?.FullName ?? string.Empty,
                        Phone = customer?.PhoneNumber ?? string.Empty,
                        Address = string.Empty,
                        Location = new Location
                        {
                            Latitude = customer?.Latitude ?? 0,
                            Longitude = customer?.Longitude ?? 0
                        }
                    },
                    CartItems = new List<CartItemInfo>
                    {
                        new CartItemInfo
                        {
                            CartItemId = cartItem?.Id.ToString() ?? string.Empty,
                            Quantity = cartItem?.Quantity ?? 0,
                            Price = (decimal)(cartItem?.Price ?? 0),
                            StoreId = store?.Id ?? string.Empty,
                            StoreName = store?.FullName ?? string.Empty,
                            Product = new ProductInfo
                            {
                                Id = product?.Id.ToString() ?? string.Empty,
                                Name = product?.Name ?? string.Empty,
                                Description = product?.Description ?? string.Empty,
                                Price = (decimal)(product?.Price ?? 0),
                                DiscountedPrice = product?.DiscountedPrice != null ? (decimal)product.DiscountedPrice : null,
                                Images = product?.Images ?? string.Empty,
                                StockQuantity = product?.StockQuantity ?? 0,
                                IsEnabled = product?.IsEnabled ?? false,
                                CreatedAt = product?.CreatedAt ?? DateTime.UtcNow
                            }
                        }
                    },
                    Stores = new List<StoreOrderInfo>
                    {
                        new StoreOrderInfo
                        {
                            StoreId = store?.Id ?? string.Empty,
                            Name = store?.FullName ?? string.Empty,
                            Logo = store?.SellerLogo ?? string.Empty,
                            Address = store?.City ?? string.Empty,
                            Location = new Location
                            {
                                Latitude = store?.Latitude ?? 0,
                                Longitude = store?.Longitude ?? 0
                            }
                        }
                    }
                };
            }).ToList();

            var response = new DriverOrdersPageResponse
            {
                Orders = orderResponses,
                TotalOrders = totalOrders,
                CurrentPage = request.Page,
                TotalPages = totalPages,
                PageSize = request.PageSize
            };

            return Ok(new { status = true, data = response });
        }
    }
}