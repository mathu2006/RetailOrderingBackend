
using Microsoft.EntityFrameworkCore;
using RetailOrdering.Api.Data;
using RetailOrdering.Api.Models;
using RetailOrdering.Api.Repositories.Interfaces;

namespace RetailOrdering.Api.Repositories.Implementations
{
    public class CartRepository : ICartRepository
    {
        private readonly Member2DbContext _context;

        public CartRepository(Member2DbContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetByUserIdAsync(int userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<CartItem?> GetCartItemAsync(
            int cartId, int cartItemId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(c =>
                    c.CartId == cartId && c.Id == cartItemId);
        }

        public async Task AddCartAsync(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
        }

        public async Task AddCartItemAsync(CartItem cartItem)
        {
            await _context.CartItems.AddAsync(cartItem);
        }

        public void RemoveCartItem(CartItem cartItem)
        {
            _context.CartItems.Remove(cartItem);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
