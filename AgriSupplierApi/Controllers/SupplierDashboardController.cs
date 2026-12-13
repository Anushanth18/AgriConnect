using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class SupplierDashboardController : ControllerBase
    {
        private readonly ISupplierDashboardService _service;

        public SupplierDashboardController(ISupplierDashboardService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized("User ID claim is missing.");

            var dashboard = await _service.GetDashboard(userId);
            return Ok(dashboard);
        }
    }
}