using System;
using System.Collections.Generic;

namespace WawApi.ViewModels
{
    public class StoreDashboardResponse
    {
        public DashboardStats Stats { get; set; }
        public List<StoreOrderResponse> RecentOrders { get; set; }
        public List<TopProductResponse> TopProducts { get; set; }
        public List<OrderStatusCount> OrdersByStatus { get; set; }
        public List<DailyRevenue> RevenueChart { get; set; }
    }

    public class DashboardStats
    {
        public int TotalOrderItems { get; set; }
        public int PendingOrderItems { get; set; }
        public int ProcessingOrderItems { get; set; }
        public int DeliveredOrderItems { get; set; }
        public double? TodayRevenue { get; set; }
        public double? WeekRevenue { get; set; }
        public double? MonthRevenue { get; set; }
        public int TotalProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int OutOfStockProducts { get; set; }
    }

    public class StoreOrderResponse
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<StoreOrderItemResponse> Items { get; set; }
        public double StoreTotalAmount { get; set; }
    }

    public class StoreOrderItemResponse
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        public double TotalPrice { get; set; }
        public string Status { get; set; }
    }

    public class TopProductResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public int TotalOrders { get; set; }
        public int TotalQuantitySold { get; set; }
        public double TotalRevenue { get; set; }
        public int CurrentStock { get; set; }
    }

    public class OrderStatusCount
    {
        public string Status { get; set; }
        public int Count { get; set; }
    }

    public class DailyRevenue
    {
        public DateTime Date { get; set; }
        public double Revenue { get; set; }
        public int OrdersCount { get; set; }
    }
} 