using FarmerApi.DTOs;
using FarmerApi.IServices;
using Microsoft.AspNetCore.Mvc;

namespace FarmerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FarmerRequestController : ControllerBase
    {
        private readonly IFarmerRequestService _service;

        public FarmerRequestController(IFarmerRequestService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRequest(FarmerRequestCreateDto request)
        {
            var result = await _service.CreateRequest(request);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRequests()
        {
            var result = await _service.GetAllRequests();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRequestById(int id)
        {
            var result = await _service.GetRequestById(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
        
        [HttpPut("Confirm/{id}")]
        public async Task<IActionResult> ConfirmRequest(int id)
        {
            var result = await _service.ConfirmRequest(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
} 
