
using RetailOrdering.Api.DTOs.Categories;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryResponseDto>> GetAllAsync();

        Task<CategoryResponseDto?> GetByIdAsync(int categoryId);

        Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto);

        Task<CategoryResponseDto?> UpdateAsync(
            int categoryId,
            CategoryUpdateDto dto);

        Task<bool> DeleteAsync(int categoryId);
    }
}