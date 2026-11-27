
using RetailOrdering.Api.Models;

namespace RetailOrdering.Api.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task<Payment?> GetByOrderIdAsync(int orderId);
        Task AddAsync(Payment payment);
        Task SaveChangesAsync();
    }
}
