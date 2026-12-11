using AgriOfficerApi.DTOs;
using AgriOfficerApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriOfficerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IOfficerAuthService _authService;

    public AuthController(IOfficerAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(OfficerLoginDto dto)
    {
        var token = await _authService.LoginAsync(dto);

        if (token is null)
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(token);
    }
}
