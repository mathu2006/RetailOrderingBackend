
using Microsoft.AspNetCore.Mvc;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CheckoutController : ControllerBase
    {
        private readonly ICheckoutService _checkoutService;

        public CheckoutController(ICheckoutService checkoutService)
        {
            _checkoutService = checkoutService;
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> Checkout(
            int userId, [FromQuery] int addressId)
        {
            try
            {
                var result = await _checkoutService.CheckoutAsync(
                    userId, addressId);

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
