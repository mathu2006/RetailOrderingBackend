
using Microsoft.AspNetCore.Mvc;
using RetailOrdering.Api.DTOs.Address;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetAll(int userId)
        {
            var result = await _addressService.GetAllAsync(userId);
            return Ok(result);
        }

        [HttpGet("{userId}/{addressId}")]
        public async Task<IActionResult> GetById(int userId, int addressId)
        {
            var result = await _addressService.GetByIdAsync(addressId, userId);

            if (result == null)
                return NotFound(new { message = "Address not found." });

            return Ok(result);
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> Create(
            int userId, [FromBody] CreateAddressDto dto)
        {
            var result = await _addressService.CreateAsync(userId, dto);
            return CreatedAtAction(
                nameof(GetById),
                new { userId, addressId = result.Id },
                result);
        }

        [HttpPut("{userId}/{addressId}")]
        public async Task<IActionResult> Update(
            int userId, int addressId, [FromBody] UpdateAddressDto dto)
        {
            var result = await _addressService.UpdateAsync(addressId, userId, dto);

            if (!result)
                return NotFound(new { message = "Address not found." });

            return Ok(new { message = "Address updated successfully." });
        }

        [HttpDelete("{userId}/{addressId}")]
        public async Task<IActionResult> Delete(int userId, int addressId)
        {
            var result = await _addressService.DeleteAsync(addressId, userId);

            if (!result)
                return NotFound(new { message = "Address not found." });

            return Ok(new { message = "Address deleted successfully." });
        }
    }
}
