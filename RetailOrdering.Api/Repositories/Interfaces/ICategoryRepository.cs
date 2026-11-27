
using RetailOrdering.Api.Models;

namespace RetailOrdering.Api.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();

        Task<Category?> GetByIdAsync(int categoryId);

        Task<Category> AddAsync(Category category);

        Task UpdateAsync(Category category);
    }
}