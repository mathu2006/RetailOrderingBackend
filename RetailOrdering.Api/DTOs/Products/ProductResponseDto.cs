
namespace RetailOrdering.Api.DTOs.Products
{
    public class ProductResponseDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public int? BrandId { get; set; }

        public string? BrandName { get; set; }

        public string? PackagingInfo { get; set; }

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public int QuantityAvailable { get; set; }

        public bool IsActive { get; set; }
    }
}
