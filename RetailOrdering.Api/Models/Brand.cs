
using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.Models;

public class Brand
{
    public int BrandId { get; set; }

    [Required]
    [MaxLength(80)]
    public string BrandName { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}
