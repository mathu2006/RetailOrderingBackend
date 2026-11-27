
using RetailOrdering.Api.Models;

namespace RetailOrdering.Api.Repositories.Interfaces
{
    public interface IBrandRepository
    {
        Task<List<Brand>> GetAllAsync();

        Task<Brand?> GetByIdAsync(int brandId);

        Task<Brand> AddAsync(Brand brand);

        Task UpdateAsync(Brand brand);
    }
}