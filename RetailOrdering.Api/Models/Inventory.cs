
using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.Models;

public class Inventory
{
    public int InventoryId { get; set; }

    public int ProductId { get; set; }

    [Range(0, int.MaxValue)]
    public int QuantityAvailable { get; set; }

    public int ReorderLevel { get; set; } = 5;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Product Product { get; set; } = null!;
}
