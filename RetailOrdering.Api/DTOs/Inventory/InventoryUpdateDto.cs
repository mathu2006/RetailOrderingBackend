using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.DTOs.Inventory
{
    public class InventoryUpdateDto
    {
        [Range(0, int.MaxValue)]
        public int QuantityAvailable { get; set; }

        [Range(0, int.MaxValue)]
        public int ReorderLevel { get; set; }
    }
}