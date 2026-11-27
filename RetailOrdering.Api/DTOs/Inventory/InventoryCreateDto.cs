using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.DTOs.Inventory
{
    public class InventoryCreateDto
    {
        [Required]
        public int ProductId { get; set; }

        [Range(0, int.MaxValue)]
        public int QuantityAvailable { get; set; }

        [Range(0, int.MaxValue)]
        public int ReorderLevel { get; set; } = 5;
    }
}