namespace RetailOrdering.Api.DTOs.Inventory
{
    public class InventoryResponseDto
    {
        public int InventoryId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int QuantityAvailable { get; set; }

        public int ReorderLevel { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}