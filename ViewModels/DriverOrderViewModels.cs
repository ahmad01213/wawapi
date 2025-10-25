using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WawApi.ViewModels
{
    public class GetDriverOrdersRequest
    {
        public string? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string SortBy { get; set; } = "created_at";
        public string SortOrder { get; set; } = "desc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class DriverOrdersPageResponse
    {
        public List<DriverOrderResponse> Orders { get; set; } = new();
        public int TotalOrders { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
    }

    public class DriverOrderResponse
    {
        public string OrderId { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DeliveryCost { get; set; }
        public CustomerInfo CustomerInfo { get; set; } = new();
        public List<CartItemInfo> CartItems { get; set; } = new();
        public List<StoreOrderInfo> Stores { get; set; } = new();
    }

    public class CartItemInfo
    {
        public string CartItemId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string StoreId { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
        public ProductInfo Product { get; set; } = new();
    }

    public class ProductInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountedPrice { get; set; }
        public string Images { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public bool IsEnabled { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CustomerInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public Location Location { get; set; } = new();
    }

    public class StoreOrderInfo
    {
        public string StoreId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Logo { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public Location Location { get; set; } = new();
        public List<OrderProductInfo> Products { get; set; } = new();
    }

    public class OrderProductInfo
    {
        public string ProductId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; } = string.Empty;
    }

    public class Location
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
} 