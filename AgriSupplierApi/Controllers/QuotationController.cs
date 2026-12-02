using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriSupplierApi.DTOs.Quotation;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class QuotationsController : ControllerBase
    {
        private readonly IQuotationService _service;

        public QuotationsController(IQuotationService service)
        {
            _service = service;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("User ID claim is missing.");
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuotation(QuotationCreateDto dto)
        {
            return Ok(await _service.CreateQuotation(dto, GetUserId()));
        }

        [HttpGet]
        public async Task<IActionResult> GetMyQuotations()
        {
            return Ok(await _service.GetMyQuotations(GetUserId()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuotationById(int id)
        {
            var result = await _service.GetQuotationById(id, GetUserId());
            if (result == null)
                return NotFound();
            return Ok(result);
        }
    }
}