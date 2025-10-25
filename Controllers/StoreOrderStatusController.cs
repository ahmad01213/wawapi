using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using WawApi.ViewModels;
using System.Security.Claims;

namespace WawApi.Controllers
{
    [ApiController]
    [Route("api/store/orders/status")]
    [Authorize(Roles = "store")]
    public class StoreOrderStatusController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public StoreOrderStatusController(AppDBcontext context)
        {
            _context = context;
        }

        private string GetStoreId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }

        [HttpPut("update")]
        public async Task<ActionResult<OrderStatusResponse>> UpdateOrderStatus([FromBody] UpdateStoreOrderStatusRequest request)
        {
            var storeId = GetStoreId();
            if (string.IsNullOrEmpty(storeId))
                return Unauthorized();

            // Validate status value
            if (!IsValidStoreStatus(request.Status))
                return BadRequest(new { status = false, message = "Invalid status value" });

          
            // Get order details for response
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id.ToString() == request.OrderId);
            order.Status = request.Status;
            await _context.SaveChangesAsync();
            if (order == null)
                return NotFound(new { status = false, message = "Order not found" });

            var response = new OrderStatusResponse
            {
                OrderId = request.OrderId, // Using cart item ID as order ID
                OrderNumber = order.Id.ToString(),// Append cart item ID to order numb
                StoreStatus = request.Status,
                DriverStatus = order.DriverId == null ? "available" : "assigned",
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = storeId
            };

            return Ok(new { status = true, data = response });
        }

        private bool IsValidStoreStatus(string status)
        {
            return status.ToLower() switch
            {
                "pending" => true,
                "accepted" => true,
                "rejected" => true,
                "ready" => true,
                "delivered" => true,
                _ => false
            };
        }

        private bool IsValidStatusTransition(string currentStatus, string newStatus)
        {
            return currentStatus.ToLower() switch
            {
                "pending" => newStatus.ToLower() == "accepted" || 
                            newStatus.ToLower() == "rejected",
                "accepted" => newStatus.ToLower() == "ready",
                "ready" => newStatus.ToLower() == "delivered",
                "rejected" => false,
                "delivered" => false,
                _ => false
            };
        }
    }
} 