
namespace RetailOrdering.Api.DTOs.Products
{
    public class ProductListDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public decimal Price { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string? BrandName { get; set; }

        public int QuantityAvailable { get; set; }
    }
}
