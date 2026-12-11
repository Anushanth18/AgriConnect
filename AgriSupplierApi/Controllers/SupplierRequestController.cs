using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/SupplierRequests")]
    public class SupplierRequestsController : ControllerBase
    {
        private readonly ISupplierRequestService _service;

        public SupplierRequestsController(
            ISupplierRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRequests()
        {
            try
            {
                var requests = await _service.GetAllRequests();

                var approvedRequests = requests
                    .Where(r => string.Equals(
                        r.Status,
                        "Approved",
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();

                return Ok(approvedRequests);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new
                {
                    message = "Unable to connect to Farmer API."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Unable to retrieve farmer requests."
                });
            }
        }
    }
}