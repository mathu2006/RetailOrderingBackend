
using RetailOrdering.Api.DTOs.Products;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductListDto>> GetAllAsync();

        Task<ProductResponseDto?> GetByIdAsync(int productId);

        Task<ProductResponseDto> CreateAsync(ProductCreateDto dto);

        Task<ProductResponseDto?> UpdateAsync(
            int productId,
            ProductUpdateDto dto);

        Task<bool> DeleteAsync(int productId);
    }
}