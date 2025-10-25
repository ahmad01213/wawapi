using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using wawapi.Models;
using wawapi.ViewModels;

namespace wawapi.Serveries.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly AppDBcontext _context;

        public OrderService(AppDBcontext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetOrders()
        {
            return await _context.Orders
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Response> UpdateOrder(Order order)
        {
            try
            {
                var existingOrder = await _context.Orders.FindAsync(order.Id);
                if (existingOrder == null)
                {
                    return new Response { Success = false, Message = "الطلب غير موجود" };
                }

                // Update properties
                existingOrder.Status = order.Status;
                existingOrder.PaymentMethod = order.PaymentMethod;
                existingOrder.Note = order.Note;
                existingOrder.DeliveryCost = order.DeliveryCost;
                existingOrder.Tax = order.Tax;
                existingOrder.TotalAmount = order.TotalAmount;
                existingOrder.DriverId = order.DriverId;

                await _context.SaveChangesAsync();
                return new Response { Success = true, Message = "تم تحديث الطلب بنجاح" };
            }
            catch (Exception ex)
            {
                return new Response { Success = false, Message = $"حدث خطأ أثناء تحديث الطلب: {ex.Message}" };
            }
        }

        public async Task<Response> DeleteOrder(int id)
        {
            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                {
                    return new Response { Success = false, Message = "الطلب غير موجود" };
                }

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                return new Response { Success = true, Message = "تم حذف الطلب بنجاح" };
            }
            catch (Exception ex)
            {
                return new Response { Success = false, Message = $"حدث خطأ أثناء حذف الطلب: {ex.Message}" };
            }
        }

        public async Task<OrderDetailsViewModel> GetOrderDetailsById(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return null;

            var customer = await _context.Users.FindAsync(order.UserId);
            var store = await _context.Users.FindAsync(order.StoreId);
            var driver = !string.IsNullOrEmpty(order.DriverId) ? await _context.Users.FindAsync(order.DriverId) : null;

            return new OrderDetailsViewModel
            {
                Order = order,
                CustomerFullName = customer?.FullName,
                CustomerUserName = customer?.UserName,
                CustomerPhoneNumber = customer?.PhoneNumber,
                CustomerProfileImage = customer?.ProfileImage,
                StoreFullName = store?.FullName,
                StorePhoneNumber = store?.PhoneNumber,
                StoreSellerLogo = store?.SellerLogo,
                DriverFullName = driver?.FullName,
                DriverUserName = driver?.UserName,
                DriverPhoneNumber = driver?.PhoneNumber,
                DriverProfileImage = driver?.ProfileImage
            };
        }

        public async Task<OrdersStatistics> GetOrdersStatistics()
        {
            var today = DateTime.Today;
            var orders = await _context.Orders.ToListAsync();

            var stats = new OrdersStatistics
            {
                TotalOrders = orders.Count,
                PendingOrders = orders.Count(o => o.Status == "Pending"),
                ProcessingOrders = orders.Count(o => o.Status == "Processing"),
                DeliveredOrders = orders.Count(o => o.Status == "Delivered"),
                CancelledOrders = orders.Count(o => o.Status == "Cancelled"),
                OrdersByDay = orders
                    .GroupBy(o => o.CreatedAt.Date)
                    .Select(g => new ChartData { Label = g.Key.ToString("dd/MM"), Value = g.Count() })
                    .OrderBy(d => d.Label)
                    .ToList(),
                OrdersByStatus = orders
                    .GroupBy(o => o.Status)
                    .Select(g => new ChartData 
                    { 
                        Label = g.Key switch 
                        {
                            "Pending" => "قيد الانتظار",
                            "Processing" => "قيد المعالجة",
                            "Delivered" => "تم التوصيل",
                            "Cancelled" => "ملغي",
                            _ => g.Key
                        },
                        Value = g.Count() 
                    })
                    .ToList()
            };

            return stats;
        }

        public async Task<EarningsStatistics> GetEarningsStatistics()
        {
            var today = DateTime.Today;
            var orders = await _context.Orders.ToListAsync();

            var stats = new EarningsStatistics
            {
                TotalEarnings = orders.Sum(o => o.TotalAmount),
                TodayEarnings = orders.Where(o => o.CreatedAt.Date == today).Sum(o => o.TotalAmount),
                ThisWeekEarnings = orders.Where(o => o.CreatedAt.Date >= today.AddDays(-7)).Sum(o => o.TotalAmount),
                ThisMonthEarnings = orders.Where(o => o.CreatedAt.Date >= today.AddDays(-30)).Sum(o => o.TotalAmount),
                EarningsByDay = orders
                    .GroupBy(o => o.CreatedAt.Date)
                    .Select(g => new ChartData { Label = g.Key.ToString("dd/MM"), Value = g.Sum(o => o.TotalAmount) })
                    .OrderBy(d => d.Label)
                    .ToList()
            };

            return stats;
        }

        public async Task<List<StoreEarning>> GetStoreEarnings()
        {
            var orders = await _context.Orders.ToListAsync();
            var stores = await _context.Users.Where(u => u.Role == "Store").ToListAsync();

            return orders
                .GroupBy(o => o.StoreId)
                .Select(g => {
                    var store = stores.FirstOrDefault(s => s.Id == g.Key);
                    return new StoreEarning
                    {
                        StoreId = g.Key,
                        StoreName = store?.FullName ?? "Unknown Store",
                        StoreLogo = store?.SellerLogo,
                        TotalEarnings = (decimal)g.Sum(o => o.TotalAmount),
                        TotalOrders = g.Count()
                    };
                })
                .OrderByDescending(s => s.TotalEarnings)
                .ToList();
        }

        public async Task<List<DriverEarning>> GetDriverEarnings()
        {
            var orders = await _context.Orders.ToListAsync();
            var drivers = await _context.Users.Where(u => u.Role == "Driver").ToListAsync();

            return orders
                .Where(o => !string.IsNullOrEmpty(o.DriverId))
                .GroupBy(o => o.DriverId)
                .Select(g => {
                    var driver = drivers.FirstOrDefault(d => d.Id == g.Key);
                    return new DriverEarning
                    {
                        DriverId = g.Key,
                        DriverName = driver?.FullName ?? "Unknown Driver",
                        DriverImage = driver?.ProfileImage,
                        TotalEarnings = (decimal)(g.Sum(o => o.DeliveryCost ?? 0)),
                        TotalDeliveries = g.Count()
                    };
                })
                .OrderByDescending(d => d.TotalEarnings)
                .ToList();
        }

        public async Task<List<Order>> GetRecentOrders(int count)
        {
            return await _context.Orders
                .OrderByDescending(o => o.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<TopPerformer>> GetTopPerformingStores(int count)
        {
            var orders = await _context.Orders.ToListAsync();
            var stores = await _context.Users.Where(u => u.Role == "Store").ToListAsync();

            return orders
                .GroupBy(o => o.StoreId)
                .Select(g => {
                    var store = stores.FirstOrDefault(s => s.Id == g.Key);
                    return new TopPerformer
                    {
                        Id = g.Key,
                        Name = store?.FullName ?? "Unknown Store",
                        Image = store?.SellerLogo,
                        TotalAmount = (decimal)g.Sum(o => o.TotalAmount),
                        TotalCount = g.Count()
                    };
                })
                .OrderByDescending(s => s.TotalAmount)
                .Take(count)
                .ToList();
        }

        public async Task<List<TopPerformer>> GetTopPerformingDrivers(int count)
        {
            var orders = await _context.Orders.ToListAsync();
            var drivers = await _context.Users.Where(u => u.Role == "Driver").ToListAsync();

            return orders
                .Where(o => !string.IsNullOrEmpty(o.DriverId))
                .GroupBy(o => o.DriverId)
                .Select(g => {
                    var driver = drivers.FirstOrDefault(d => d.Id == g.Key);
                    return new TopPerformer
                    {
                        Id = g.Key,
                        Name = driver?.FullName ?? "Unknown Driver",
                        Image = driver?.ProfileImage,
                        TotalAmount = (decimal)(g.Sum(o => o.DeliveryCost ?? 0)),
                        TotalCount = g.Count()
                    };
                })
                .OrderByDescending(d => d.TotalAmount)
                .Take(count)
                .ToList();
        }
    }
} 