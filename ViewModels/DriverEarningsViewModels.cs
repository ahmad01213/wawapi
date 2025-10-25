using System;
using System.Collections.Generic;

namespace WawApi.ViewModels
{
    public class DriverEarningsResponse
    {
        public EarningsSummary Summary { get; set; } = new();
        public List<EarningsDetail> Details { get; set; } = new();
    }

    public class EarningsSummary
    {
        public decimal TotalEarnings { get; set; }
        public decimal TodayEarnings { get; set; }
        public decimal ThisWeekEarnings { get; set; }
        public decimal ThisMonthEarnings { get; set; }
        public int TotalDeliveries { get; set; }
        public int TodayDeliveries { get; set; }
        public int ThisWeekDeliveries { get; set; }
        public int ThisMonthDeliveries { get; set; }
    }

    public class EarningsDetail
    {
        public string OrderId { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public decimal Amount { get; set; }
        public decimal DeliveryCost { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
        public List<OrderItemDetail> Items { get; set; } = new();
    }

    public class OrderItemDetail
    {
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; } = string.Empty;
    }
} 