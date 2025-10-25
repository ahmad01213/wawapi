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
    [Route("api/store/dashboard")]
    [Authorize(Roles = "store")]
    public class StoreDashboardController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public StoreDashboardController(AppDBcontext context)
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
        public async Task<ActionResult<StoreDashboardResponse>> GetDashboard()
        {
            var storeId = GetStoreId();
            var now = DateTime.UtcNow;
            var today = now.Date;
            var weekStart = today.AddDays(-7);
            var monthStart = today.AddDays(-30);

            // Get store products first
            var products = await _context.Products
                .Where(p => p.SellerId == storeId)
                .Select(p => new { p.Id, p.Name, p.Images, p.StockQuantity })
                .ToListAsync();

            var productIds = products.Select(p => p.Id).ToList();

            // Get all cart items for this store's products within the last month
            var monthCartItems = await _context.CartItems
                .Where(ci => productIds.Contains(ci.ProductId) && ci.OrderId != 0)
                .ToListAsync();

            // Get related orders
            var orderIds = monthCartItems.Select(ci => ci.OrderId.Value).Distinct().ToList();
            var orders = await _context.Orders
                .Where(o => orderIds.Contains(o.Id) && o.CreatedAt >= monthStart)
                .ToListAsync();

            // Get users for these orders
            var userIds = orders.Select(o => o.UserId).Distinct().ToList();
            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FullName })
                .ToDictionaryAsync(u => u.Id, u => u.FullName);

            // Create lookup dictionaries
            var productsDict = products.ToDictionary(p => p.Id, p => p);
            var ordersDict = orders.ToDictionary(o => o.Id, o => o);

            // Filter cart items to only those with valid orders in the time range
            monthCartItems = monthCartItems
                .Where(ci => ordersDict.ContainsKey(ci.OrderId.Value) && 
                           ordersDict[ci.OrderId.Value].CreatedAt >= monthStart)
                .ToList();

            // Calculate dashboard stats
            var stats = new DashboardStats
            {
                TotalOrderItems = monthCartItems.Count,
                PendingOrderItems = monthCartItems.Count(ci => ci.Status == "pending"),
                ProcessingOrderItems = monthCartItems.Count(ci => ci.Status == "processing"),
                DeliveredOrderItems = monthCartItems.Count(ci => ci.Status == "delivered"),
                TodayRevenue = monthCartItems
                    .Where(ci => ordersDict[ci.OrderId.Value].CreatedAt.Date == today)
                    .Sum(ci => ci.Price * ci.Quantity),
                WeekRevenue = monthCartItems
                    .Where(ci => ordersDict[ci.OrderId.Value].CreatedAt >= weekStart)
                    .Sum(ci => ci.Price * ci.Quantity),
                MonthRevenue = monthCartItems.Sum(ci => ci.Price * ci.Quantity),
                TotalProducts = products.Count,
                LowStockProducts = products.Count(p => p.StockQuantity <= 10 && p.StockQuantity > 0),
                OutOfStockProducts = products.Count(p => p.StockQuantity == 0)
            };

            // Get recent orders
            var recentOrderIds = monthCartItems
                .GroupBy(ci => ci.OrderId)
                .OrderByDescending(g => ordersDict[g.Key.Value].CreatedAt)
                .Take(10)
                .Select(g => g.Key.Value)
                .ToList();

            var recentOrders = recentOrderIds
                .Select(orderId =>
                {
                    var order = ordersDict[orderId];
                    var orderItems = monthCartItems.Where(ci => ci.OrderId == orderId).ToList();

                    return new StoreOrderResponse
                    {
                        OrderId = orderId,
                        OrderNumber = order.OrderNumber,
                        CustomerName = users[order.UserId],
                        CreatedAt = order.CreatedAt,
                        Items = orderItems.Select(ci =>
                        {
                            var product = productsDict[ci.ProductId];
                            return new StoreOrderItemResponse
                            {
                                Id = ci.Id,
                                ProductId = ci.ProductId,
                                ProductName = product.Name,
                                ProductImage = product.Images?.Split(',').FirstOrDefault(),
                                Quantity = ci.Quantity,
                                Price = ci.Price ?? 0,
                                TotalPrice = (ci.Price ?? 0) * ci.Quantity,
                                Status = ci.Status
                            };
                        }).ToList(),
                        StoreTotalAmount = orderItems.Sum(ci => (ci.Price ?? 0) * ci.Quantity)
                    };
                })
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            // Get top products
            var topProducts = monthCartItems
                .GroupBy(ci => ci.ProductId)
                .Select(g =>
                {
                    var product = productsDict[g.Key];
                    return new TopProductResponse
                    {
                        Id = g.Key,
                        Name = product.Name,
                        Image = product.Images?.Split(',').FirstOrDefault(),
                        TotalOrders = g.Select(ci => ci.OrderId).Distinct().Count(),
                        TotalQuantitySold = g.Sum(ci => ci.Quantity),
                        TotalRevenue = g.Sum(ci => (ci.Price ?? 0) * ci.Quantity),
                        CurrentStock = product.StockQuantity
                    };
                })
                .OrderByDescending(tp => tp.TotalRevenue)
                .Take(5)
                .ToList();

            // Get orders by status
            var ordersByStatus = monthCartItems
                .GroupBy(ci => ci.Status)
                .Select(g => new OrderStatusCount
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToList();

            // Get daily revenue for the last 7 days
            var revenueChart = monthCartItems
                .GroupBy(ci => ordersDict[ci.OrderId.Value].CreatedAt.Date)
                .Where(g => g.Key >= weekStart)
                .Select(g => new DailyRevenue
                {
                    Date = g.Key,
                    Revenue = g.Sum(ci => (ci.Price ?? 0) * ci.Quantity),
                    OrdersCount = g.Select(ci => ci.OrderId).Distinct().Count()
                })
                .OrderBy(d => d.Date)
                .ToList();

            // Fill in missing dates with zero values
            var allDates = Enumerable.Range(0, 7)
                .Select(i => today.AddDays(-i))
                .OrderBy(date => date);

            var completeRevenueChart = allDates
                .GroupJoin(
                    revenueChart,
                    date => date,
                    revenue => revenue.Date,
                    (date, revenues) => revenues.FirstOrDefault() ?? new DailyRevenue
                    {
                        Date = date,
                        Revenue = 0,
                        OrdersCount = 0
                    }
                )
                .ToList();

            return Ok(new StoreDashboardResponse
            {
                Stats = stats,
                RecentOrders = recentOrders,
                TopProducts = topProducts,
                OrdersByStatus = ordersByStatus,
                RevenueChart = completeRevenueChart
            });
        }
    }
} 