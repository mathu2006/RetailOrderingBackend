
using RetailOrdering.Api.DTOs.Categories;
using RetailOrdering.Api.Models;
using RetailOrdering.Api.Repositories.Interfaces;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // Get all active categories
        public async Task<List<CategoryResponseDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();

            return categories
                .Where(c => c.IsActive)
                .Select(MapToResponse)
                .ToList();
        }

        // Get category by ID
        public async Task<CategoryResponseDto?> GetByIdAsync(int categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);

            if (category == null || !category.IsActive)
                return null;

            return MapToResponse(category);
        }

        // Create category
        public async Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto)
        {
            var categories = await _categoryRepository.GetAllAsync();

            bool alreadyExists = categories.Any(c =>
                c.CategoryName.Equals(
                    dto.CategoryName.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
                throw new ArgumentException("Category already exists.");

            var category = new Category
            {
                CategoryName = dto.CategoryName.Trim(),
                Description = dto.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdCategory =
                await _categoryRepository.AddAsync(category);

            return MapToResponse(createdCategory);
        }

        // Update category
        public async Task<CategoryResponseDto?> UpdateAsync(
            int categoryId,
            CategoryUpdateDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);

            if (category == null || !category.IsActive)
                return null;

            var categories = await _categoryRepository.GetAllAsync();

            bool duplicate = categories.Any(c =>
                c.CategoryId != categoryId &&
                c.CategoryName.Equals(
                    dto.CategoryName.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (duplicate)
                throw new ArgumentException("Category name already exists.");

            category.CategoryName = dto.CategoryName.Trim();
            category.Description = dto.Description;
            category.IsActive = dto.IsActive;

            await _categoryRepository.UpdateAsync(category);

            return MapToResponse(category);
        }

        // Soft delete category
        public async Task<bool> DeleteAsync(int categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);

            if (category == null || !category.IsActive)
                return false;

            category.IsActive = false;

            await _categoryRepository.UpdateAsync(category);

            return true;
        }

        // Convert Category model into response DTO
        private static CategoryResponseDto MapToResponse(Category category)
        {
            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt
            };
        }
    }
}