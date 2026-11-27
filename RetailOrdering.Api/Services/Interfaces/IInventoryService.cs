
using RetailOrdering.Api.DTOs.Inventory;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<List<InventoryResponseDto>> GetAllAsync();

        Task<InventoryResponseDto?> GetByProductIdAsync(int productId);

        Task<InventoryResponseDto> CreateAsync(
            InventoryCreateDto dto);

        Task<InventoryResponseDto?> UpdateStockAsync(
            int productId,
            InventoryUpdateDto dto);

        Task<bool> DeleteAsync(int productId);
    }
}
