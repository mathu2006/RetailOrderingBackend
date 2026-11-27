
using Microsoft.EntityFrameworkCore;
using RetailOrdering.Api.DTOs.Inventory;
using RetailOrdering.Api.Repositories.Interfaces;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Services.Implementations
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;

        public InventoryService(
            IInventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        // GET: All inventory
        public async Task<List<InventoryResponseDto>> GetAllAsync()
        {
            var inventories = await _inventoryRepository.GetAllAsync();

            return inventories
                .Where(i => i.Product.IsActive)
                .Select(i => MapToDto(i))
                .ToList();
        }

        // GET: Inventory by Product ID
        public async Task<InventoryResponseDto?> GetByProductIdAsync(
            int productId)
        {
            var inventory =
                await _inventoryRepository.GetByProductIdAsync(productId);

            if (inventory == null || !inventory.Product.IsActive)
                return null;

            return MapToDto(inventory);
        }

        // POST: Create inventory
        public async Task<InventoryResponseDto> CreateAsync(
            InventoryCreateDto dto)
        {
            var product =
                await _inventoryRepository.GetProductByIdAsync(dto.ProductId);

            if (product == null || !product.IsActive)
                throw new InvalidOperationException(
                    "Invalid or inactive product.");

            var existingInventory =
                await _inventoryRepository.GetByProductIdAsync(dto.ProductId);

            if (existingInventory != null)
                throw new InvalidOperationException(
                    "Inventory already exists for this product.");

            var inventory = new Models.Inventory
            {
                ProductId = dto.ProductId,
                QuantityAvailable = dto.QuantityAvailable,
                ReorderLevel = dto.ReorderLevel,
                UpdatedAt = DateTime.UtcNow
            };

            await _inventoryRepository.AddAsync(inventory);

            var createdInventory =
                await _inventoryRepository.GetByProductIdAsync(dto.ProductId);

            return MapToDto(createdInventory!);
        }

        // PUT: Update stock
        public async Task<InventoryResponseDto?> UpdateStockAsync(
            int productId,
            InventoryUpdateDto dto)
        {
            var inventory =
                await _inventoryRepository.GetByProductIdAsync(productId);

            if (inventory == null || !inventory.Product.IsActive)
                return null;

            inventory.QuantityAvailable = dto.QuantityAvailable;
            inventory.ReorderLevel = dto.ReorderLevel;
            inventory.UpdatedAt = DateTime.UtcNow;

            await _inventoryRepository.UpdateAsync(inventory);

            return MapToDto(inventory);
        }

        // DELETE: Delete inventory by Product ID
        public async Task<bool> DeleteAsync(int productId)
        {
            var inventory =
                await _inventoryRepository.GetByProductIdAsync(productId);

            if (inventory == null || !inventory.Product.IsActive)
                return false;

            await _inventoryRepository.DeleteAsync(inventory);

            return true;
        }

        // Convert entity to DTO
        private static InventoryResponseDto MapToDto(
            Models.Inventory inventory)
        {
            return new InventoryResponseDto
            {
                InventoryId = inventory.InventoryId,
                ProductId = inventory.ProductId,
                ProductName = inventory.Product.ProductName,
                QuantityAvailable = inventory.QuantityAvailable,
                ReorderLevel = inventory.ReorderLevel,
                UpdatedAt = inventory.UpdatedAt
            };
        }
    }
}
