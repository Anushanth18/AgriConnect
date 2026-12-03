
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
            var result = await _farmerService.RegisterFarmer(farmer);

            return Ok(result);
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
        [HttpGet("Dashboard/{farmerId}")]
        public async Task<IActionResult> GetFarmerDashboard(int farmerId)
        {
            var result = await _farmerService.GetFarmerDashboard(farmerId);

            if (result == null)

                return NotFound();

            return Ok(result);
        }
    }
}

