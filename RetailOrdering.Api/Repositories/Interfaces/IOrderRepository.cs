
using RetailOrdering.Api.Models;

namespace RetailOrdering.Api.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetByUserIdAsync(int userId);
        Task<Order?> GetByIdAsync(int orderId, int userId);
        Task AddAsync(Order order);
        Task SaveChangesAsync();
    }
}
