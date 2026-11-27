
using RetailOrdering.Api.DTOs.Address;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface IAddressService
    {
        Task<List<AddressResponseDto>> GetAllAsync(int userId);
        Task<AddressResponseDto?> GetByIdAsync(int addressId, int userId);
        Task<AddressResponseDto> CreateAsync(int userId, CreateAddressDto dto);
        Task<bool> UpdateAsync(int addressId, int userId, UpdateAddressDto dto);
        Task<bool> DeleteAsync(int addressId, int userId);
    }
}
