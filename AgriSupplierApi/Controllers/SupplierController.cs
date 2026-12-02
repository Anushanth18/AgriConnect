using System.Security.Claims;
using AgriSupplierApi.DTOs.Supplier;
using AgriSupplierApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class SupplierController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SupplierController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("User ID claim is missing.");
        }

        [HttpPost]
        public async Task<IActionResult> CreateSupplier(SupplierCreateDto dto)
        {
            try
            {
                var result = await _supplierService.CreateSupplier(dto, GetUserId());
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplier(int id)
        {
            var supplier = await _supplierService.GetSupplierById(id);
            if (supplier == null)
                return NotFound("Supplier not found.");
            return Ok(supplier);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(
            int id, SupplierUpdateDto dto)
        {
            var result = await _supplierService.UpdateSupplier(id, dto, GetUserId());
            if (result == null)
                return NotFound("Supplier not found.");
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var result = await _supplierService.DeleteSupplier(id, GetUserId());
            if (!result)
                return NotFound("Supplier not found.");
            return Ok("Supplier deleted successfully.");
        }
    }
}