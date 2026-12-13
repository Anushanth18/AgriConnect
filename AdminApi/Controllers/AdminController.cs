
using Microsoft.AspNetCore.Mvc;
using AdminApi.Data;
using AdminApi.Entities;

namespace AdminApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AdminDbContext _context;

        public AdminController(AdminDbContext context)
        {
            _context = context;
        }

        // Get all admins
        
        [HttpGet]
        public IActionResult GetAllAdmins()
        {
            var admins = _context.Admins
             .Select(a => new
            {
                a.AdminId,
                a.Name,
                a.Email,
                a.PhoneNumber
            })
            .ToList();

        return Ok(admins);
        }
    }
}
