
using RetailOrdering.Api.DTOs.Orders;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderHistoryDto>> GetOrderHistoryAsync(int userId);
        Task<OrderResponseDto?> GetOrderByIdAsync(int orderId, int userId);
    }
}
