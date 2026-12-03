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
    }
}