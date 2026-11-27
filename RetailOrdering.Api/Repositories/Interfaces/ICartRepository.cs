
using RetailOrdering.Api.Models;

namespace RetailOrdering.Api.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart?> GetByUserIdAsync(int userId);

        Task<CartItem?> GetCartItemAsync(int cartId, int cartItemId);

        Task AddCartAsync(Cart cart);

        Task AddCartItemAsync(CartItem cartItem);

        void RemoveCartItem(CartItem cartItem);

        Task SaveChangesAsync();
    }
}
