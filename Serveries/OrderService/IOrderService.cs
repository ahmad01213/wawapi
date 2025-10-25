using wawapi.Models;
using wawapi.ViewModels;

namespace wawapi.Serveries.OrderService
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetOrders();
        Task<Order> GetOrderById(int id);
        Task<Response> UpdateOrder(Order order);
        Task<Response> DeleteOrder(int id);
        Task<OrderDetailsViewModel> GetOrderDetailsById(int id);
        Task<OrdersStatistics> GetOrdersStatistics();
        Task<EarningsStatistics> GetEarningsStatistics();
        Task<List<StoreEarning>> GetStoreEarnings();
        Task<List<DriverEarning>> GetDriverEarnings();
        Task<List<Order>> GetRecentOrders(int count);
        Task<List<TopPerformer>> GetTopPerformingStores(int count);
        Task<List<TopPerformer>> GetTopPerformingDrivers(int count);
    }
} 