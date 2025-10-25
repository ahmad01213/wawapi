using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using WawApi.ViewModels;
using System.Security.Claims;

namespace WawApi.Controllers
{
    [ApiController]
    [Route("api/driver/home")]
    [Authorize(Roles = "driver")]
    public class DriverHomeController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public DriverHomeController(AppDBcontext context)
        {
            _context = context;
        }

        private string GetDriverId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }

        [HttpGet]
        public async Task<ActionResult<DriverHomeResponse>> GetHomeData()
        {
            var driverId = GetDriverId();
            if (string.IsNullOrEmpty(driverId))
                return Unauthorized();

            // Get driver's current orders
            var currentOrders = await _context.Orders
                .Where(o => o.DriverId == driverId )
                .ToListAsync();

            // Get available orders
            var availableOrders = await _context.Orders
                .Where(o => o.DriverId == "-" && o.Status == "accepted")
                .ToListAsync();

            // Get all orders for this driver
            var allDriverOrders = await _context.Orders
                .Where(o => o.DriverId == driverId)
                .ToListAsync();

            // Calculate stats
            var stats = new DriverStats
            {
                TotalDeliveries = allDriverOrders.Count(o => o.Status == "delivered"),
                TodayDeliveries = allDriverOrders.Count(o => o.Status == "delivered" && 
                    o.CreatedAt.Date == DateTime.UtcNow.Date),
                TotalEarnings = (decimal)allDriverOrders
                    .Where(o => o.Status == "delivered")
                    .Sum(o => o.DeliveryCost ?? 0),
                TodayEarnings = (decimal)allDriverOrders
                    .Where(o => o.Status == "delivered" && o.CreatedAt.Date == DateTime.UtcNow.Date)
                    .Sum(o => o.DeliveryCost ?? 0),
                ActiveOrders = currentOrders.Count,
                AvailableOrders = availableOrders.Count
            };

            // Get users and stores info
            var userIds = currentOrders.Select(o => o.UserId)
                .Union(availableOrders.Select(o => o.UserId))
                .Union(currentOrders.Select(o => o.StoreId))
                .Distinct();

            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            // Map orders to response format
            var currentOrderResponses = currentOrders.Select(order =>
            {
                var customer = users.FirstOrDefault(u => u.Id == order.UserId);
                var store = users.FirstOrDefault(u => u.Id == order.StoreId);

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
                        Address =  string.Empty,
                        Location = new Location
                        {
                            Latitude = customer?.Latitude ?? 0,
                            Longitude = customer?.Longitude ?? 0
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

            var availableOrderResponses = availableOrders.Select(order =>
            {
                var customer = users.FirstOrDefault(u => u.Id == order.UserId);
                var store = users.FirstOrDefault(u => u.Id == order.StoreId);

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
                        Address =  string.Empty,
                        Location = new Location
                        {
                            Latitude = customer?.Latitude ?? 0,
                            Longitude = customer?.Longitude ?? 0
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

            var response = new DriverHomeResponse
            {
                Stats = stats,
                CurrentOrders = currentOrderResponses,
                AvailableOrders = availableOrderResponses
            };

            return Ok(new { status = true, data = response });
        }
    }
} 