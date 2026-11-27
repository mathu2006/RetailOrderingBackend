
using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.DTOs.Products
{
    public class ProductUpdateDto
    {
        [Required]
        [MaxLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public int? BrandId { get; set; }

        [MaxLength(200)]
        public string? PackagingInfo { get; set; }

        [Required]
        [Range(0.01, 999999)]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; }
    }
}
