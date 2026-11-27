
using Microsoft.AspNetCore.Mvc;
using RetailOrdering.Api.DTOs.Payments;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // Create payment
        [HttpPost]
        public async Task<IActionResult> CreatePayment(
            [FromBody] CreatePaymentDto dto)
        {
            try
            {
                var result = await _paymentService.CreateAsync(dto);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Get payment by order ID
        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetPaymentByOrderId(int orderId)
        {
            var result = await _paymentService.GetByOrderIdAsync(orderId);

            if (result == null)
                return NotFound(new { message = "Payment not found." });

            return Ok(result);
        }
    }
}
