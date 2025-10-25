using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using WawApi.ViewModels;
using System.Security.Claims;

namespace WawApi.Controllers
{
    [ApiController]
    [Route("api/driver/orders/status")]
    [Authorize(Roles = "driver")]
    public class DriverOrderStatusController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public DriverOrderStatusController(AppDBcontext context)
        {
            _context = context;
        }

        private string GetDriverId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }

        [HttpPost("accept")]
        public async Task<ActionResult<OrderStatusResponse>> AcceptAvailableOrder([FromBody] AcceptAvailableOrderRequest request)
        {
            var driverId = GetDriverId();
            if (string.IsNullOrEmpty(driverId))
                return Unauthorized();

            // Check if order is available
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id.ToString() == request.OrderId && 
                                       
                                        o.Status == "accepted");

            if (order == null)
                return NotFound(new { status = false, message = "Order not found or not available" });

            // Update order with driver ID
            order.DriverId = driverId;
            order.Status = "assigned";
            order.CreatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var response = new OrderStatusResponse
            {
                OrderId = order.Id.ToString(),
                OrderNumber = order.OrderNumber,
                StoreStatus = "accepted",
                DriverStatus = "assigned",
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = driverId
            };

            return Ok(new { status = true, data = response });
        }

        [HttpPut("update")]
        public async Task<ActionResult<OrderStatusResponse>> UpdateOrderStatus([FromBody] UpdateDriverOrderStatusRequest request)
        {
            var driverId = GetDriverId();
            if (string.IsNullOrEmpty(driverId))
                return Unauthorized();

            // Validate status value
            if (!IsValidDriverStatus(request.Status))
                return BadRequest(new { status = false, message = "Invalid status value" });

         


            // Get order details for response
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id.ToString() == request.OrderId);
            order.Status= request.Status;
            await _context.SaveChangesAsync();

            if (order == null)
                return NotFound(new { status = false, message = "Order not found" });

            var response = new OrderStatusResponse
            {
                OrderId = request.OrderId,
                OrderNumber =request.OrderId,
                StoreStatus = "ready",
                DriverStatus = request.Status,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = driverId
            };

            return Ok(new { status = true, data = response });
        }

        private bool IsValidDriverStatus(string status)
        {
            return status.ToLower() switch
            {
                "assigned" => true,
                "delivered" => true,
                _ => false
            };
        }

        private bool IsValidStatusTransition(string currentStatus, string newStatus)
        {
            return currentStatus.ToLower() switch
            {
                "assigned" => newStatus.ToLower() == "delivered",
                "delivered" => false,
                _ => false
            };
        }
    }
} 