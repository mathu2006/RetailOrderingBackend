
using System;
using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.Models;

public class Product
{
    public int ProductId { get; set; }

    [Required]
    [MaxLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public int CategoryId { get; set; }

    public int? BrandId { get; set; }

    [MaxLength(200)]
    public string? PackagingInfo { get; set; }

    [Range(0.01, 999999)]
    public decimal Price { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public Category Category { get; set; } = null!;

    public Brand? Brand { get; set; }

    public Inventory? Inventory { get; set; }
}