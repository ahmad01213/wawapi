using System;
using System.Collections.Generic;

namespace WawApi.ViewModels
{
    public class SubmitOrderRequest
    {
        public int AddressId { get; set; }
        public string PaymentMethod { get; set; } // "cash" or "card"
        public string? Note { get; set; }
    }

    public class GetOrdersRequest
    {
        public string? Status { get; set; } // Filter by status
        public string? PaymentMethod { get; set; } // Filter by payment method
        public DateTime? FromDate { get; set; } // Filter by date range
        public DateTime? ToDate { get; set; }
        public string SortBy { get; set; } = "date_desc"; // date_desc, date_asc, amount_desc, amount_asc
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class OrdersPageResponse
    {
        public List<OrderResponse> Orders { get; set; }
        public int TotalOrders { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }

    public class OrderResponse
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string Status { get; set; }
        public double TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string? Note { get; set; }
        public double? DeliveryCost { get; set; }
        public double? Tax { get; set; }
        public DateTime CreatedAt { get; set; }
        public AddressResponse DeliveryAddress { get; set; }
        public List<OrderItemResponse> Items { get; set; }
    }

    public class OrderItemResponse
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        public double TotalPrice { get; set; }
    }
} 