
using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.DTOs.Categories
{
    public class CategoryUpdateDto
    {
        [Required]
        [MaxLength(80)]
        public string CategoryName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}
