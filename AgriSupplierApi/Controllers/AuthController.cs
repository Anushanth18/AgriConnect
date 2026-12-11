using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs.Auth;
using AgriSupplierApi.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher<Supplier> _passwordHasher;

        public AuthController(
            AppDbContext context,
            IConfiguration configuration,
            IPasswordHasher<Supplier> passwordHasher)
        {
            _context = context;
            _configuration = configuration;
            _passwordHasher = passwordHasher;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(SupplierRegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserId) || dto.Password.Length < 8)
                return BadRequest("User ID and a password with at least 8 characters are required.");

            if (await _context.Suppliers.AnyAsync(s => s.UserId == dto.UserId.Trim()))
                return Conflict("This supplier user ID is already registered.");

            var supplier = new Supplier
            {
                UserId = dto.UserId.Trim(),
                BusinessName = dto.BusinessName?.Trim() ?? "",
                ContactNumber = dto.ContactNumber?.Trim() ?? "",
                Email = dto.Email?.Trim() ?? "",
                Address = dto.Address?.Trim() ?? "",
                Description = dto.Description?.Trim() ?? ""
            };
            supplier.PasswordHash = _passwordHasher.HashPassword(supplier, dto.Password);

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            return Ok(new { supplier.SupplierId, supplier.UserId, message = "Supplier account created successfully." });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var supplier = await _context.Suppliers
                .SingleOrDefaultAsync(s => s.UserId == request.UserId.Trim());

            if (supplier == null)
                return Unauthorized("Invalid user ID or password.");

            var passwordResult = _passwordHasher.VerifyHashedPassword(
                supplier, supplier.PasswordHash, request.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid user ID or password.");

            if (passwordResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                supplier.PasswordHash = _passwordHasher.HashPassword(supplier, request.Password);
                await _context.SaveChangesAsync();
            }

            return Ok(CreateLoginResponse(supplier.UserId));
        }

        private LoginResponseDto CreateLoginResponse(string userId)
        {
            var jwt = _configuration.GetSection("Jwt");
            var key = jwt["Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured.");
            var expiresAtUtc = DateTime.UtcNow.AddMinutes(jwt.GetValue("ExpireMinutes", 60));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, userId),
                new Claim(ClaimTypes.Role, "Supplier"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: expiresAtUtc,
                signingCredentials: credentials);

            return new LoginResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAtUtc = expiresAtUtc
            };
        }
    }
}
