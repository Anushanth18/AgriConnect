using Microsoft.AspNetCore.Mvc;
using AdminApi.IServices;

namespace AdminApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        public AnalyticsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpGet]
        public IActionResult GetAnalytics()
        {
            return Ok(_analyticsService.GetAnalytics());
        }
    }
}
