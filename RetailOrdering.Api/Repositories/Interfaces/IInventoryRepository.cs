
using RetailOrdering.Api.Models;

namespace RetailOrdering.Api.Repositories.Interfaces
{
    public interface IInventoryRepository
    {
        Task<List<Inventory>> GetAllAsync();

        Task<Inventory?> GetByProductIdAsync(int productId);

        Task<Product?> GetProductByIdAsync(int productId);

        Task AddAsync(Inventory inventory);

        Task UpdateAsync(Inventory inventory);

        Task DeleteAsync(Inventory inventory);
    }
}
