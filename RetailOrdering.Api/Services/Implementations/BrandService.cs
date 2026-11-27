using RetailOrdering.Api.DTOs.Brands;
using RetailOrdering.Api.Models;
using RetailOrdering.Api.Repositories.Interfaces;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Services.Implementations
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _brandRepository;

        public BrandService(IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }

        public async Task<List<BrandResponseDto>> GetAllAsync()
        {
            var brands = await _brandRepository.GetAllAsync();

            return brands
                .Where(b => b.IsActive)
                .Select(MapToDto)
                .ToList();
        }

        public async Task<BrandResponseDto?> GetByIdAsync(int brandId)
        {
            var brand = await _brandRepository.GetByIdAsync(brandId);

            if (brand == null || !brand.IsActive)
                return null;

            return MapToDto(brand);
        }

        public async Task<BrandResponseDto> CreateAsync(BrandCreateDto dto)
        {
            var brands = await _brandRepository.GetAllAsync();

            bool exists = brands.Any(b =>
                b.BrandName.ToLower() == dto.BrandName.Trim().ToLower());

            if (exists)
                throw new InvalidOperationException("Brand name already exists.");

            var brand = new Brand
            {
                BrandName = dto.BrandName.Trim(),
                Description = dto.Description?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _brandRepository.AddAsync(brand);

            return MapToDto(brand);
        }

        public async Task<BrandResponseDto?> UpdateAsync(
            int brandId,
            BrandUpdateDto dto)
        {
            var brand = await _brandRepository.GetByIdAsync(brandId);

            if (brand == null)
                return null;

            var brands = await _brandRepository.GetAllAsync();

            bool duplicate = brands.Any(b =>
                b.BrandId != brandId &&
                b.BrandName.ToLower() == dto.BrandName.Trim().ToLower());

            if (duplicate)
                throw new InvalidOperationException("Brand name already exists.");

            brand.BrandName = dto.BrandName.Trim();
            brand.Description = dto.Description?.Trim();
            brand.IsActive = dto.IsActive;

            await _brandRepository.UpdateAsync(brand);

            return MapToDto(brand);
        }

        public async Task<bool> DeleteAsync(int brandId)
        {
            var brand = await _brandRepository.GetByIdAsync(brandId);

            if (brand == null || !brand.IsActive)
                return false;

            // Soft delete
            brand.IsActive = false;

            await _brandRepository.UpdateAsync(brand);

            return true;
        }

        private static BrandResponseDto MapToDto(Brand brand)
        {
            return new BrandResponseDto
            {
                BrandId = brand.BrandId,
                BrandName = brand.BrandName,
                Description = brand.Description,
                IsActive = brand.IsActive,
                CreatedAt = brand.CreatedAt
            };
        }
    }
}