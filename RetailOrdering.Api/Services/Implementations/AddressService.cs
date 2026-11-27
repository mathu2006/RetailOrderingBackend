
using RetailOrdering.Api.DTOs.Address;
using RetailOrdering.Api.Models;
using RetailOrdering.Api.Repositories.Interfaces;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Services.Implementations
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _repository;

        public AddressService(IAddressRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AddressResponseDto>> GetAllAsync(int userId)
        {
            var addresses = await _repository.GetByUserIdAsync(userId);

            return addresses.Select(a => new AddressResponseDto
            {
                Id = a.Id,
                FullName = a.FullName,
                PhoneNumber = a.PhoneNumber,
                AddressLine = a.AddressLine,
                City = a.City,
                State = a.State,
                PostalCode = a.PostalCode,
                Country = a.Country,
                IsDefault = a.IsDefault
            }).ToList();
        }

        public async Task<AddressResponseDto?> GetByIdAsync(int addressId, int userId)
        {
            var a = await _repository.GetByIdAsync(addressId, userId);

            if (a == null) return null;

            return new AddressResponseDto
            {
                Id = a.Id,
                FullName = a.FullName,
                PhoneNumber = a.PhoneNumber,
                AddressLine = a.AddressLine,
                City = a.City,
                State = a.State,
                PostalCode = a.PostalCode,
                Country = a.Country,
                IsDefault = a.IsDefault
            };
        }

        public async Task<AddressResponseDto> CreateAsync(int userId, CreateAddressDto dto)
        {
            var address = new Address
            {
                UserId = userId,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                AddressLine = dto.AddressLine,
                City = dto.City,
                State = dto.State,
                PostalCode = dto.PostalCode,
                Country = dto.Country,
                IsDefault = dto.IsDefault
            };

            await _repository.AddAsync(address);
            await _repository.SaveChangesAsync();

            return await GetByIdAsync(address.Id, userId)
                ?? throw new InvalidOperationException("Address creation failed.");
        }

        public async Task<bool> UpdateAsync(int addressId, int userId, UpdateAddressDto dto)
        {
            var address = await _repository.GetByIdAsync(addressId, userId);

            if (address == null) return false;

            address.FullName = dto.FullName;
            address.PhoneNumber = dto.PhoneNumber;
            address.AddressLine = dto.AddressLine;
            address.City = dto.City;
            address.State = dto.State;
            address.PostalCode = dto.PostalCode;
            address.Country = dto.Country;
            address.IsDefault = dto.IsDefault;
            address.UpdatedAt = DateTime.UtcNow;

            _repository.Update(address);
            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int addressId, int userId)
        {
            var address = await _repository.GetByIdAsync(addressId, userId);

            if (address == null) return false;

            _repository.Delete(address);
            await _repository.SaveChangesAsync();

            return true;
        }
    }
}
