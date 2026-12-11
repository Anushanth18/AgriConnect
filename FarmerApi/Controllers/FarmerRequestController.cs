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
        
        [HttpPut("Confirm/{id}/supplier")]
        public async Task<IActionResult> ConfirmSupplier(int id, ConfirmSupplyRequestDto confirmation)
        {
            try
            {
                var result = await _service.ConfirmSupplier(id, confirmation);
                return result == null ? NotFound() : Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Confirm/{id}")]
        public async Task<IActionResult> ConfirmRequest(int id)
        {
            return BadRequest("Select an approved supplier quotation instead.");
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateRequestStatus(int id, [FromBody] string status)
        {
            try
            {
                var result = await _service.UpdateRequestStatus(id, status);
                if (!result)
                    return NotFound($"Request with ID {id} not found.");
                return Ok(new { RequestId = id, Status = status });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
