using RetailOrdering.Api.DTOs.Brands;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface IBrandService
    {
        Task<List<BrandResponseDto>> GetAllAsync();

        Task<BrandResponseDto?> GetByIdAsync(int brandId);

        Task<BrandResponseDto> CreateAsync(BrandCreateDto dto);

        Task<BrandResponseDto?> UpdateAsync(
            int brandId,
            BrandUpdateDto dto);

        Task<bool> DeleteAsync(int brandId);
    }
}