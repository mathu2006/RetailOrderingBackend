
using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.DTOs.Categories
{
    public class CategoryCreateDto
    {
        [Required]
        [MaxLength(80)]
        public string CategoryName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }
    }
}
