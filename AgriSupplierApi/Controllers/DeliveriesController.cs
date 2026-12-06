using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriSupplierApi.DTOs.Delivery;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class DeliveriesController : ControllerBase
    {
        private readonly IDeliveryService _service;

        public DeliveriesController(IDeliveryService service)
        {
            _service = service;
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            DeliveryStatusUpdateDto dto)
        {
            var result = await _service.UpdateDeliveryStatus(id, dto);

            if (!result)
                return BadRequest("Unable to update delivery status.");

            return Ok("Delivery status updated successfully.");
        }
    }
}