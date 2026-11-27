
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetailOrdering.Api.DTOs.Inventory;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // GET: api/Inventory
        [HttpGet]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetAll()
        {
            var inventory = await _inventoryService.GetAllAsync();

            return Ok(inventory);
        }

        // GET: api/Inventory/1
        [HttpGet("{productId}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            var inventory =
                await _inventoryService.GetByProductIdAsync(productId);

            if (inventory == null)
            {
                return NotFound(new
                {
                    message = "Inventory record not found."
                });
            }

            return Ok(inventory);
        }

        // POST: api/Inventory
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(InventoryCreateDto dto)
        {
            try
            {
                var inventory = await _inventoryService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetByProductId),
                    new { productId = inventory.ProductId },
                    inventory
                );
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/Inventory/1
        [HttpPut("{productId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStock(
            int productId,
            InventoryUpdateDto dto)
        {
            var inventory =
                await _inventoryService.UpdateStockAsync(productId, dto);

            if (inventory == null)
            {
                return NotFound(new
                {
                    message = "Inventory record not found."
                });
            }

            return Ok(new
            {
                message = "Inventory updated successfully.",
                data = inventory
            });
        }

        // DELETE: api/Inventory/1
        [HttpDelete("{productId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int productId)
        {
            bool deleted = await _inventoryService.DeleteAsync(productId);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Inventory record not found."
                });
            }

            return Ok(new
            {
                message = "Inventory deleted successfully."
            });
        }
    }
}
