
using Microsoft.AspNetCore.Mvc;
using RetailOrdering.Api.DTOs.Cart;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetCart(int userId)
        {
            var result = await _cartService.GetCartAsync(userId);
            return Ok(result);
        }

        [HttpPost("{userId}/items")]
        public async Task<IActionResult> AddToCart(
            int userId, [FromBody] AddToCartDto dto)
        {
            var result = await _cartService.AddToCartAsync(userId, dto);
            return Ok(result);
        }

        [HttpPut("{userId}/items/{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem(
            int userId, int cartItemId, [FromBody] UpdateCartItemDto dto)
        {
            var result = await _cartService.UpdateCartItemAsync(
                userId, cartItemId, dto);

            if (!result)
                return NotFound(new { message = "Cart item not found." });

            return Ok(new { message = "Cart item updated successfully." });
        }

        [HttpDelete("{userId}/items/{cartItemId}")]
        public async Task<IActionResult> RemoveCartItem(
            int userId, int cartItemId)
        {
            var result = await _cartService.RemoveCartItemAsync(
                userId, cartItemId);

            if (!result)
                return NotFound(new { message = "Cart item not found." });

            return Ok(new { message = "Cart item removed successfully." });
        }
    }
}
