using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.DTOs.Brands
{
    public class BrandUpdateDto
    {
        [Required]
        [MaxLength(80)]
        public string BrandName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}