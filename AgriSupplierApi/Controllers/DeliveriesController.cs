using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/Deliveries")]
    public class DeliveriesController : ControllerBase
    {
        private readonly IDeliveryService _service;

        public DeliveriesController(IDeliveryService service)
        {
            _service = service;
        }

        private string? GetUserId()
        {
            return User.FindFirstValue(
                ClaimTypes.NameIdentifier);
        }

        // GET ALL ASSIGNED DELIVERIES

        [HttpGet]
        public async Task<IActionResult> GetMyDeliveries()
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var deliveries = await _service
                    .GetMyDeliveries(userId);

                return Ok(deliveries);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new
                {
                    message = "Unable to connect to Farmer API."
                });
            }
        }

        // GET SINGLE DELIVERY

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDeliveryById(
            int id)
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var delivery = await _service
                    .GetDeliveryById(id, userId);

                if (delivery == null)
                {
                    return NotFound(new
                    {
                        message = "Assigned delivery not found."
                    });
                }

                return Ok(delivery);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new
                {
                    message = "Unable to connect to Farmer API."
                });
            }
        }

        // UPDATE DELIVERY STATUS

        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateDeliveryStatus(
            int id,
            [FromBody] DeliveryStatusRequest dto)
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            if (string.IsNullOrWhiteSpace(dto.Status))
            {
                return BadRequest(new
                {
                    message = "Delivery status is required."
                });
            }

            try
            {
                var delivery = await _service
                    .UpdateDeliveryStatus(
                        id,
                        dto.Status,
                        userId);

                if (delivery == null)
                {
                    return NotFound(new
                    {
                        message =
                            "Order not found or not assigned to you."
                    });
                }

                return Ok(delivery);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new
                {
                    message = "Unable to connect to Farmer API."
                });
            }
        }

        // DELIVERY STATUS REQUEST MODEL

        public class DeliveryStatusRequest
        {
            public string Status { get; set; } = "";
        }
    }
}