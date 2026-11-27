
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetailOrdering.Api.DTOs.Brands;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        // GET: api/Brands
        [HttpGet]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _brandService.GetAllAsync();
            return Ok(brands);
        }

        // GET: api/Brands/1
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetById(int id)
        {
            var brand = await _brandService.GetByIdAsync(id);

            if (brand == null)
                return NotFound(new { message = "Brand not found." });

            return Ok(brand);
        }

        // POST: api/Brands
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(BrandCreateDto dto)
        {
            try
            {
                var brand = await _brandService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = brand.BrandId },
                    brand);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // PUT: api/Brands/1
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            BrandUpdateDto dto)
        {
            try
            {
                var brand = await _brandService.UpdateAsync(id, dto);

                if (brand == null)
                    return NotFound(new { message = "Brand not found." });

                return Ok(brand);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // DELETE: api/Brands/1
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _brandService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Brand not found." });

            return Ok(new
            {
                message = "Brand deactivated successfully."
            });
        }
    }
}
