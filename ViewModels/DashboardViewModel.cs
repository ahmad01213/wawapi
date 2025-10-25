using wawapi.Models;

namespace wawapi.ViewModels
{
    public class DashboardViewModel
    {
        public OrdersStatistics OrdersStats { get; set; }
        public EarningsStatistics EarningsStats { get; set; }
        public GrowthStatistics GrowthStats { get; set; }
        public List<StoreEarning> StoreEarnings { get; set; }
        public List<DriverEarning> DriverEarnings { get; set; }
        public List<Order> RecentOrders { get; set; }
        public List<TopPerformer> TopStores { get; set; }
        public List<TopPerformer> TopDrivers { get; set; }
    }

    public class OrdersStatistics
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public int CancelledOrders { get; set; }
        public List<ChartData> OrdersByDay { get; set; }
        public List<ChartData> OrdersByStatus { get; set; }
    }

    public class EarningsStatistics
    {
        public double TotalEarnings { get; set; }
        public double TodayEarnings { get; set; }
        public double ThisWeekEarnings { get; set; }
        public double ThisMonthEarnings { get; set; }
        public List<ChartData> EarningsByDay { get; set; }
    }

    public class GrowthStatistics
    {
        public int TotalCustomers { get; set; }
        public int TotalDrivers { get; set; }
        public int TotalStores { get; set; }
        public List<ChartData> CustomersGrowth { get; set; }
        public List<ChartData> DriversGrowth { get; set; }
        public List<ChartData> StoresGrowth { get; set; }
    }

    public class StoreEarning
    {
        public string StoreId { get; set; }
        public string StoreName { get; set; }
        public string StoreLogo { get; set; }
        public decimal TotalEarnings { get; set; }
        public int TotalOrders { get; set; }
    }

    public class DriverEarning
    {
        public string DriverId { get; set; }
        public string DriverName { get; set; }
        public string DriverImage { get; set; }
        public decimal TotalEarnings { get; set; }
        public int TotalDeliveries { get; set; }
    }

    public class TopPerformer
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalCount { get; set; }
    }

    public class ChartData
    {
        public string Label { get; set; }
        public double Value { get; set; }
    }
} 