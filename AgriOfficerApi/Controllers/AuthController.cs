using AgriOfficerApi.Data;
using AgriOfficerApi.DTOs;
using AgriOfficerApi.Entities;
using AgriOfficerApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriOfficerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IOfficerAuthService _authService;
    private readonly OfficerDbContext _context;
    private readonly IPasswordHasher<OfficerAccount> _passwordHasher;

    public AuthController(
        IOfficerAuthService authService,
        OfficerDbContext context,
        IPasswordHasher<OfficerAccount> passwordHasher)
    {
        _authService = authService;
        _context = context;
        _passwordHasher = passwordHasher;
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

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(OfficerRegisterDto dto)
    {
        var email = dto.Email.Trim().ToUpperInvariant();
        if (await _context.OfficerAccounts.AnyAsync(a => a.Email == email))
            return Conflict("This email is already registered.");

        var officer = new OfficerAccount { Email = email, IsActive = true };
        officer.PasswordHash = _passwordHasher.HashPassword(officer, dto.Password);
        _context.OfficerAccounts.Add(officer);
        await _context.SaveChangesAsync();

        return Ok(new { officer.Id, officer.Email, message = "Officer account created successfully." });
    }
}
