using Microsoft.AspNetCore.Mvc;
using wawapi.Serveries.OrderService;
using wawapi.Serveries.UserService;
using wawapi.ViewModels;

namespace wawapi.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;

        public DashboardController(IOrderService orderService, IUserService userService)
        {
            _orderService = orderService;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var dashboardData = new DashboardViewModel
            {
                // Get orders statistics
                OrdersStats = await _orderService.GetOrdersStatistics(),
                
                // Get earnings statistics
                EarningsStats = await _orderService.GetEarningsStatistics(),
                
                // Get growth statistics
                GrowthStats = await _userService.GetGrowthStatistics(),
                
                // Get store and driver earnings
                StoreEarnings = await _orderService.GetStoreEarnings(),
                DriverEarnings = await _orderService.GetDriverEarnings(),
                
                // Get recent orders
                RecentOrders = await _orderService.GetRecentOrders(5),
                
                // Get top performing stores
                TopStores = await _orderService.GetTopPerformingStores(5),
                
                // Get top performing drivers
                TopDrivers = await _orderService.GetTopPerformingDrivers(5)
            };

            return View(dashboardData);
        }

        public IActionResult Analytics()
        {
            return View();
        }

        public IActionResult Settings()
        {
            return View();
        }
    }
} 