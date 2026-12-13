
using Microsoft.AspNetCore.Mvc;
using FarmerApi.DTOs;
using FarmerApi.IServices;

namespace FarmerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FarmerController : ControllerBase
    {
        private readonly IFarmerService _farmerService;

        public FarmerController(IFarmerService farmerService)
        {
            _farmerService = farmerService;
        }

        // POST: api/Farmer/Register
        [HttpPost("Register")]
        public async Task<IActionResult> RegisterFarmer(
            FarmerRegisterDto farmer)
        {
            // Use the same registration logic for both public routes.
            return await new AuthController(
                HttpContext.RequestServices.GetRequiredService<FarmerApi.Data.FarmerDbContext>(),
                HttpContext.RequestServices.GetRequiredService<IConfiguration>()).Register(farmer);
        }

        // GET: api/Farmer
        [HttpGet]
        public async Task<IActionResult> GetFarmers()
        {
            var farmers = await _farmerService.GetAllFarmers();

            return Ok(farmers);
        }

        // GET: api/Farmer/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFarmerById(int id)
        {
            var farmer = await _farmerService.GetFarmerById(id);

            if (farmer == null)
            {
                return NotFound("Farmer not found");
            }

            return Ok(farmer);
        }
        
        //Dashboard
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Farmer")]
        [HttpGet("Dashboard/{farmerId}")]
        public async Task<IActionResult> GetFarmerDashboard(int farmerId)
        {
            if (User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value != farmerId.ToString())
                return Forbid();
            var result = await _farmerService.GetFarmerDashboard(farmerId);

            if (result == null)

                return NotFound();

            return Ok(result);
        }

        // PUT: api/Farmer/{id}/profile - Update farmer address and phone number
        [HttpPut("{id}/profile")]
        public async Task<IActionResult> UpdateFarmerProfile(int id, FarmerUpdateDto updateDto)
        {
            var result = await _farmerService.UpdateFarmerProfile(id, updateDto);

            if (result == null)
                return NotFound("Farmer not found");

            return Ok(result);
        }
    }
}

