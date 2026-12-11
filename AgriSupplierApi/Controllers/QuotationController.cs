using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AgriSupplierApi.DTOs.Quotation;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/Quotations")]
    public class QuotationsController : ControllerBase
    {
        private readonly IQuotationService _service;

        public QuotationsController(IQuotationService service)
        {
            _service = service;
        }

        private string? GetUserId()
        {
            return User.FindFirstValue(
                ClaimTypes.NameIdentifier);
        }

        // CREATE QUOTATION

        [HttpPost]
        public async Task<IActionResult> CreateQuotation(
            [FromBody] QuotationCreateDto dto)
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var quotation = await _service
                    .CreateQuotation(dto, userId);

                return Ok(quotation);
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
        }

        // GET LOGGED-IN SUPPLIER QUOTATIONS

        [HttpGet]
        public async Task<IActionResult> GetMyQuotations()
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var quotations = await _service
                .GetMyQuotations(userId);

            return Ok(quotations);
        }

        // GET SINGLE QUOTATION

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetQuotationById(int id)
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var quotation = await _service
                .GetQuotationById(id, userId);

            if (quotation == null)
            {
                return NotFound(new
                {
                    message = "Quotation not found."
                });
            }

            return Ok(quotation);
        }

        // GET QUOTATIONS BY FARMER REQUEST

        [AllowAnonymous]
        [HttpGet("request/{requestId:int}")]
        public async Task<IActionResult> GetQuotationsByRequest(
            int requestId)
        {
            if (requestId <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid request ID."
                });
            }

            var quotations = await _service
                .GetQuotationsByRequest(requestId);

            return Ok(quotations);
        }

        // EDIT QUOTATION

        [HttpPut("{id:int}")]
        public async Task<IActionResult> EditQuotation(
            int id,
            [FromBody] QuotationCreateDto dto)
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var quotation = await _service
                    .EditQuotation(id, dto, userId);

                if (quotation == null)
                {
                    return NotFound(new
                    {
                        message = "Quotation not found."
                    });
                }

                return Ok(quotation);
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
        }

        // DELETE QUOTATION

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteQuotation(int id)
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var deleted = await _service
                    .DeleteQuotation(id, userId);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = "Quotation not found."
                    });
                }

                return Ok(new
                {
                    message = "Quotation deleted successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // OFFICER APPROVAL / REJECTION

        [AllowAnonymous]
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateQuotationStatus(
            int id,
            [FromBody] string status)
        {
            try
            {
                var quotation = await _service
                    .UpdateQuotationStatus(id, status);

                if (quotation == null)
                {
                    return NotFound(new
                    {
                        message = "Quotation not found."
                    });
                }

                return Ok(quotation);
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
        }
    }
}