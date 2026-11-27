
using RetailOrdering.Api.DTOs.Products;
using RetailOrdering.Api.Models;
using RetailOrdering.Api.Repositories.Interfaces;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IBrandRepository _brandRepository;

        public ProductService(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IBrandRepository brandRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _brandRepository = brandRepository;
        }

        // Get all active products
        public async Task<List<ProductListDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return products
                .Where(p => p.IsActive)
                .Select(p => new ProductListDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    CategoryName = p.Category.CategoryName,
                    BrandName = p.Brand?.BrandName,
                    QuantityAvailable =
                        p.Inventory?.QuantityAvailable ?? 0
                })
                .ToList();
        }

        // Get product by ID
        public async Task<ProductResponseDto?> GetByIdAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);

            if (product == null || !product.IsActive)
                return null;

            return MapToResponse(product);
        }

        // Create product
        public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

            if (category == null || !category.IsActive)
                throw new ArgumentException("Invalid or inactive category.");

            if (dto.BrandId.HasValue)
            {
                var brand = await _brandRepository.GetByIdAsync(dto.BrandId.Value);

                if (brand == null || !brand.IsActive)
                    throw new ArgumentException("Invalid or inactive brand.");
            }

            var product = new Product
            {
                ProductName = dto.ProductName,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId,
                PackagingInfo = dto.PackagingInfo,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,

                Inventory = new Inventory
                {
                    QuantityAvailable = dto.QuantityAvailable,
                    ReorderLevel = dto.ReorderLevel,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            var createdProduct = await _productRepository.AddAsync(product);

            // Reload product with related category and brand
            var savedProduct = await _productRepository
                .GetByIdAsync(createdProduct.ProductId);

            return MapToResponse(savedProduct!);
        }

        // Update product
        public async Task<ProductResponseDto?> UpdateAsync(
            int productId,
            ProductUpdateDto dto)
        {
            var product = await _productRepository.GetByIdAsync(productId);

            if (product == null || !product.IsActive)
                return null;

            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

            if (category == null || !category.IsActive)
                throw new ArgumentException("Invalid or inactive category.");

            if (dto.BrandId.HasValue)
            {
                var brand = await _brandRepository.GetByIdAsync(dto.BrandId.Value);

                if (brand == null || !brand.IsActive)
                    throw new ArgumentException("Invalid or inactive brand.");
            }

            product.ProductName = dto.ProductName;
            product.Description = dto.Description;
            product.CategoryId = dto.CategoryId;
            product.BrandId = dto.BrandId;
            product.PackagingInfo = dto.PackagingInfo;
            product.Price = dto.Price;
            product.ImageUrl = dto.ImageUrl;
            product.IsActive = dto.IsActive;
            product.UpdatedAt = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product);

            var updatedProduct = await _productRepository
                .GetByIdAsync(productId);

            return MapToResponse(updatedProduct!);
        }

        // Soft delete product
        public async Task<bool> DeleteAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);

            if (product == null || !product.IsActive)
                return false;

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product);

            return true;
        }

        // Convert Product model into response DTO
        private static ProductResponseDto MapToResponse(Product product)
        {
            return new ProductResponseDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Description = product.Description,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.CategoryName,
                BrandId = product.BrandId,
                BrandName = product.Brand?.BrandName,
                PackagingInfo = product.PackagingInfo,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                QuantityAvailable =
                    product.Inventory?.QuantityAvailable ?? 0,
                IsActive = product.IsActive
            };
        }
    }
}