using Microsoft.AspNetCore.Mvc;
using wawapi.Models;
using wawapi.Serveries.OrderService;
using wawapi.ViewModels;

namespace wawapi.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: Orders
        public async Task<IActionResult> Index(string search, string status, string paymentMethod)
        {
            var orders = await _orderService.GetOrders();
            
            // Apply filters
            if (!string.IsNullOrEmpty(search))
            {
                orders = orders.Where(o => 
                    o.OrderNumber.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    o.UserId.Contains(search, StringComparison.OrdinalIgnoreCase)
                );
            }

            if (!string.IsNullOrEmpty(status))
            {
                orders = orders.Where(o => o.Status == status);
            }

            if (!string.IsNullOrEmpty(paymentMethod))
            {
                orders = orders.Where(o => o.PaymentMethod == paymentMethod);
            }

            return View(orders);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var orderDetails = await _orderService.GetOrderDetailsById(id);
            if (orderDetails == null)
                return NotFound();
            return View(orderDetails);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _orderService.GetOrderById(id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Order order)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await _orderService.UpdateOrder(order);
                if (result.Success)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result.Message);
            }
            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _orderService.GetOrderById(id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _orderService.DeleteOrder(id);
            if (result.Success)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(await _orderService.GetOrderById(id));
        }
    }
} 