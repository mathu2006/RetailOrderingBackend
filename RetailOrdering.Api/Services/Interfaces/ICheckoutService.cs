
using RetailOrdering.Api.DTOs.Orders;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface ICheckoutService
    {
        Task<OrderResponseDto> CheckoutAsync(int userId, int addressId);
    }
}
