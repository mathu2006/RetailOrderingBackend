using RetailOrdering.Api.Models;

namespace RetailOrdering.Api.Repositories.Interfaces
{
    public interface IAddressRepository
    {
        Task<List<Address>> GetByUserIdAsync(int userId);

        Task<Address?> GetByIdAsync(int addressId, int userId);

        Task AddAsync(Address address);

        void Update(Address address);

        void Delete(Address address);

        Task SaveChangesAsync();
    }
}