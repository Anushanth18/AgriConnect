using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class SupplierRequestsController : ControllerBase
    {
        private readonly ISupplierRequestService _service;

        public SupplierRequestsController(ISupplierRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRequests()
        {
            var requests = await _service.GetAllRequests();

            return Ok(requests);
        }
    }
}