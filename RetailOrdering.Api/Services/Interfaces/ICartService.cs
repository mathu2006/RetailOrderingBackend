
using RetailOrdering.Api.DTOs.Cart;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface ICartService
    {
        Task<CartResponseDto> GetCartAsync(int userId);
        Task<CartResponseDto> AddToCartAsync(int userId, AddToCartDto dto);
        Task<bool> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDto dto);
        Task<bool> RemoveCartItemAsync(int userId, int cartItemId);
    }
}
