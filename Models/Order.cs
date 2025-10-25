using System;

namespace wawapi.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string StoreId { get; set; }
        public string DriverId { get; set; }
        public string OrderNumber { get; set; }
        public string Status { get; set; }
        public double TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string? Note { get; set; }
        public double? DeliveryCost { get; set; }
        public double? Tax { get; set; }
 
        public int AddressId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}