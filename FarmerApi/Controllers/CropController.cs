using FarmerApi.DTOs;
using FarmerApi.IServices;
using Microsoft.AspNetCore.Mvc;

namespace FarmerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CropController : ControllerBase
    {
        private readonly ICropService _cropService;

        public CropController(ICropService cropService)
        {
            _cropService = cropService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCrop(CropCreateDto crop)
        {
            var result = await _cropService.CreateCrop(crop);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCrops()
        {
            var crops = await _cropService.GetAllCrops();
            return Ok(crops);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCropById(int id)
        {
            var crop = await _cropService.GetCropById(id);

            if (crop == null)
                return NotFound("Crop not found");

            return Ok(crop);
        }

        // PUT: api/Crop/{id} - Update crop quantity and price
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCrop(int id, CropUpdateDto updateDto)
        {
            var result = await _cropService.UpdateCrop(id, updateDto);

            if (result == null)
                return NotFound("Crop not found");

            return Ok(result);
        }

        // DELETE: api/Crop/{id} - Delete an existing crop
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCrop(int id)
        {
            var deleted = await _cropService.DeleteCrop(id);

            if (!deleted)
                return NotFound("Crop not found");

            return NoContent();
        }
    }
}