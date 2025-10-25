using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using WawApi.ViewModels;
using System.Security.Claims;

namespace WawApi.Controllers
{
    [ApiController]
    [Route("api/driver/earnings")]
    [Authorize(Roles = "driver")]
    public class DriverEarningsController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public DriverEarningsController(AppDBcontext context)
        {
            _context = context;
        }

        private string GetDriverId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }

        [HttpGet]
        public async Task<ActionResult<DriverEarningsResponse>> GetEarnings()
        {
            var driverId = GetDriverId();
            if (string.IsNullOrEmpty(driverId))
                return Unauthorized();

            var today = DateTime.UtcNow.Date;
            var weekStart = today.AddDays(-(int)today.DayOfWeek);
            var monthStart = new DateTime(today.Year, today.Month, 1);

            // Get all delivered orders for the driver
            var deliveredOrders = await _context.CartItems
                .Where(ci => ci.DriverId == driverId && ci.Status == "delivered")
                .ToListAsync();

            // Get related data
            var orderIds = deliveredOrders.Select(ci => ci.OrderId).Where(id => id.HasValue).Select(id => id.Value).Distinct();
            var productIds = deliveredOrders.Select(ci => ci.ProductId).Distinct();
            var userIds = deliveredOrders.Select(ci => ci.UserId).Distinct();
            var storeIds = deliveredOrders.Select(ci => ci.StoreId).Where(id => !string.IsNullOrEmpty(id)).Distinct();

            var orders = await _context.Orders.Where(o => orderIds.Contains(o.Id)).ToListAsync();
            var products = await _context.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();
            var users = await _context.Users.Where(u => userIds.Contains(u.Id)).ToListAsync();
            var stores = await _context.Users.Where(u => storeIds.Contains(u.Id) && u.Role == "store").ToListAsync();

            // Calculate summary statistics
            var summary = new EarningsSummary
            {
                TotalEarnings = (decimal)deliveredOrders.Sum(ci => (ci.Price ?? 0) * ci.Quantity),
                TodayEarnings = (decimal)deliveredOrders.Where(ci => ci.CreatedAt.Date == today)
                    .Sum(ci => (ci.Price ?? 0) * ci.Quantity),
                ThisWeekEarnings = (decimal)deliveredOrders.Where(ci => ci.CreatedAt.Date >= weekStart)
                    .Sum(ci => (ci.Price ?? 0) * ci.Quantity),
                ThisMonthEarnings = (decimal)deliveredOrders.Where(ci => ci.CreatedAt.Date >= monthStart)
                    .Sum(ci => (ci.Price ?? 0) * ci.Quantity),
                TotalDeliveries = deliveredOrders.Count,
                TodayDeliveries = deliveredOrders.Count(ci => ci.CreatedAt.Date == today),
                ThisWeekDeliveries = deliveredOrders.Count(ci => ci.CreatedAt.Date >= weekStart),
                ThisMonthDeliveries = deliveredOrders.Count(ci => ci.CreatedAt.Date >= monthStart)
            };

            // Get detailed earnings information
            var details = deliveredOrders
                .GroupBy(ci => ci.OrderId)
                .Where(g => g.Key.HasValue)
                .Select(g =>
                {
                    var order = orders.FirstOrDefault(o => o.Id == g.Key);
                    var user = users.FirstOrDefault(u => u.Id == g.First().UserId);
                    var store = stores.FirstOrDefault(s => s.Id == g.First().StoreId);

                    return new EarningsDetail
                    {
                        OrderId = order?.Id.ToString() ?? string.Empty,
                        OrderNumber = order?.OrderNumber ?? string.Empty,
                        CreatedAt = g.First().CreatedAt,
                        Amount = (decimal)g.Sum(ci => ((ci.Price ?? 0) * ci.Quantity)),
                        DeliveryCost = (decimal)(order?.DeliveryCost ?? 0),
                        CustomerName = user?.FullName ?? string.Empty,
                        CustomerPhone = user?.PhoneNumber ?? string.Empty,
                        StoreName = store?.FullName ?? string.Empty,
                        Items = g.Select(ci =>
                        {
                            var product = products.FirstOrDefault(p => p.Id == ci.ProductId);
                            return new OrderItemDetail
                            {
                                ProductName = product?.Name ?? string.Empty,
                                Quantity = ci.Quantity,
                                Price = (decimal)(ci.Price ?? 0),
                                Image = product?.Images?.Split(',')[0] ?? string.Empty
                            };
                        }).ToList()
                    };
                })
                .OrderByDescending(d => d.CreatedAt)
                .ToList();

            var response = new DriverEarningsResponse
            {
                Summary = summary,
                Details = details
            };

            return Ok(new { status = true, data = response });
        }
    }
} 