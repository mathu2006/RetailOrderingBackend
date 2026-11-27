
using RetailOrdering.Api.DTOs.Cart;
using RetailOrdering.Api.Models;
using RetailOrdering.Api.Repositories.Interfaces;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _repository;

        public CartService(ICartRepository repository)
        {
            _repository = repository;
        }

        public async Task<CartResponseDto> GetCartAsync(int userId)
        {
            var cart = await _repository.GetByUserIdAsync(userId);

            if (cart == null)
            {
                return new CartResponseDto
                {
                    UserId = userId,
                    Items = new List<CartItemResponseDto>(),
                    TotalAmount = 0
                };
            }

            return MapCart(cart);
        }

        public async Task<CartResponseDto> AddToCartAsync(
            int userId, AddToCartDto dto)
        {
            var cart = await _repository.GetByUserIdAsync(userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                await _repository.AddCartAsync(cart);
                await _repository.SaveChangesAsync();
            }

            var item = cart.CartItems
                .FirstOrDefault(i => i.ProductId == dto.ProductId);

            if (item != null)
            {
                item.Quantity += dto.Quantity;
                item.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                await _repository.AddCartItemAsync(new CartItem
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    UnitPrice = 0
                });
            }

            await _repository.SaveChangesAsync();
            return await GetCartAsync(userId);
        }

        public async Task<bool> UpdateCartItemAsync(
            int userId, int cartItemId, UpdateCartItemDto dto)
        {
            var cart = await _repository.GetByUserIdAsync(userId);
            if (cart == null) return false;

            var item = await _repository.GetCartItemAsync(cart.Id, cartItemId);
            if (item == null) return false;

            item.Quantity = dto.Quantity;
            item.UpdatedAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveCartItemAsync(int userId, int cartItemId)
        {
            var cart = await _repository.GetByUserIdAsync(userId);
            if (cart == null) return false;

            var item = await _repository.GetCartItemAsync(cart.Id, cartItemId);
            if (item == null) return false;

            _repository.RemoveCartItem(item);
            await _repository.SaveChangesAsync();
            return true;
        }

        private static CartResponseDto MapCart(Cart cart)
        {
            var items = cart.CartItems.Select(i =>
                new CartItemResponseDto
                {
                    CartItemId = i.Id,
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    SubTotal = i.Quantity * i.UnitPrice
                }).ToList();

            return new CartResponseDto
            {
                CartId = cart.Id,
                UserId = cart.UserId,
                Items = items,
                TotalAmount = items.Sum(i => i.SubTotal)
            };
        }
    }
}
