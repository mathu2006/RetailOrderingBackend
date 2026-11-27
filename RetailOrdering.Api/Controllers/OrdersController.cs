
using Microsoft.AspNetCore.Mvc;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // Get customer's order history
        [HttpGet("history/{userId}")]
        public async Task<IActionResult> GetOrderHistory(int userId)
        {
            var result = await _orderService.GetOrderHistoryAsync(userId);
            return Ok(result);
        }

        // Get a specific order
        [HttpGet("{userId}/{orderId}")]
        public async Task<IActionResult> GetOrderById(
            int userId, int orderId)
        {
            var result = await _orderService.GetOrderByIdAsync(
                orderId, userId);

            if (result == null)
                return NotFound(new { message = "Order not found." });

            return Ok(result);
        }
    }
}
