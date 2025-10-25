using System;

namespace WawApi.ViewModels
{
    // Store Order Statuses
    public enum StoreOrderStatus
    {
        Pending = 0,    // Initial status when order is placed
        Accepted = 1,   // Store has accepted the order
        Rejected = 2,   // Store has rejected the order
        Ready = 3,      // Store has prepared the order
        Cancelled = 4   // Store has cancelled the order
    }

    // Driver Order Statuses
    public enum DriverOrderStatus
    {
        Available = 0,  // Order is available for drivers
        Accepted = 1,   // Driver has accepted the order
        PickedUp = 2,   // Driver has picked up all items from stores
        Delivering = 3, // Driver is delivering the order
        Delivered = 4,  // Order has been delivered
        Cancelled = 5   // Driver has cancelled the order
    }

    public class UpdateStoreOrderStatusRequest
    {
        public string OrderId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;  // "pending", "accepted", "rejected", "ready", "cancelled"
        public string? RejectionReason { get; set; } = string.Empty;
    }

    public class UpdateDriverOrderStatusRequest
    {
        public string OrderId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;  // "available", "accepted", "pickedup", "delivering", "delivered", "cancelled"
        public string? CancellationReason { get; set; }= string.Empty;  
    }

    public class AcceptAvailableOrderRequest
    {
        public string OrderId { get; set; } = string.Empty;
    }

    public class OrderStatusResponse
    {
        public string OrderId { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public string StoreStatus { get; set; } = string.Empty;
        public string DriverStatus { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
    }
} 