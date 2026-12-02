using System.Security.Claims;
using AgriSupplierApi.DTOs.Inventory;
using AgriSupplierApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("User ID claim is missing.");
        }

        [HttpPost]
        public async Task<IActionResult> AddInventory(InventoryCreateDto dto)
        {
            return Ok(await _inventoryService.AddInventory(dto, GetUserId()));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInventory()
        {
            return Ok(await _inventoryService.GetAllInventory(GetUserId()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInventoryById(int id)
        {
            var result = await _inventoryService.GetInventoryById(id, GetUserId());
            if (result == null)
                return NotFound("Inventory item not found.");
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInventory(
            int id, InventoryUpdateDto dto)
        {
            var result = await _inventoryService.UpdateInventory(id, dto, GetUserId());
            if (result == null)
                return NotFound("Inventory item not found.");
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var result = await _inventoryService.DeleteInventory(id, GetUserId());
            if (!result)
                return NotFound("Inventory item not found.");
            return Ok("Inventory deleted successfully.");
        }
    }
}