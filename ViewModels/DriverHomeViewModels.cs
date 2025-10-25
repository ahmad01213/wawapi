using System;
using System.Collections.Generic;

namespace WawApi.ViewModels
{
    public class DriverHomeResponse
    {
        public DriverStats Stats { get; set; } = new();
        public List<DriverOrderResponse> CurrentOrders { get; set; } = new();
        public List<DriverOrderResponse> AvailableOrders { get; set; } = new();
    }

    public class DriverStats
    {
        public int TotalDeliveries { get; set; }
        public int TodayDeliveries { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal TodayEarnings { get; set; }
        public int ActiveOrders { get; set; }
        public int AvailableOrders { get; set; }
    }
} 