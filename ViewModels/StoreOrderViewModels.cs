using System;
using System.Collections.Generic;

namespace WawApi.ViewModels
{
    public class GetStoreOrdersRequest
    {
        public string? Status { get; set; }
        public string? PaymentMethod { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string SortBy { get; set; } = "date_desc"; // date_desc, date_asc, amount_desc, amount_asc
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class StoreOrdersPageResponse
    {
        public List<StoreOrderDetailResponse> Orders { get; set; }
        public int TotalOrders { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }

    public class StoreOrderDetailResponse
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string Status { get; set; }
        public double StoreTotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime CreatedAt { get; set; }
        public AddressResponse DeliveryAddress { get; set; }
        public List<StoreOrderItemDetailResponse> Items { get; set; }
    }

    public class StoreOrderItemDetailResponse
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
} 