using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FarmerApi.Data;
using FarmerApi.Entities;
using FarmerApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FarmerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly FarmerDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(FarmerDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(FarmerRegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Email) || dto.Password.Length < 8)
                return BadRequest("Full name, email, and a password with at least 8 characters are required.");

            var email = dto.Email.Trim().ToLowerInvariant();
            if (await _context.Farmers.AnyAsync(f => f.Email.ToLower() == email))
                return Conflict("This email is already registered.");

            var farmer = new Farmer
            {
                VerificationKey = Guid.NewGuid(),
                FullName = dto.FullName.Trim(),
                Email = email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                PhoneNumber = dto.PhoneNumber?.Trim() ?? ""
            };

            _context.Farmers.Add(farmer);
            await _context.SaveChangesAsync();

            return Ok(new { farmer.FarmerId, farmer.FullName, farmer.Email, message = "Registration submitted. Wait for Agriculture Officer approval." });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(FarmerLoginDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var farmer = await _context.Farmers.SingleOrDefaultAsync(f => f.Email.ToLower() == email);

            if (farmer == null || !BCrypt.Net.BCrypt.Verify(dto.Password, farmer.Password))
                return Unauthorized(new { message = "Invalid email or password." });

            if (farmer.VerificationKey is Guid verificationKey)
            {
                try
                {
                    var connection = _configuration.GetConnectionString("OfficerVerificationConnection")
                        ?? throw new InvalidOperationException("Officer verification connection is missing.");
                    var options = new DbContextOptionsBuilder<DbContext>().UseSqlServer(connection).Options;
                    await using var officerDb = new DbContext(options);
                    var statuses = await officerDb.Database.SqlQuery<string>($"SELECT [Status] AS [Value] FROM [dbo].[FarmerVerifications] WHERE [RegistrationKey] = {verificationKey} AND [FarmerId] = {farmer.FarmerId}").ToListAsync();
                    if (statuses.Count != 1 || statuses[0] != "Approved")
                        return StatusCode(403, new { message = statuses.Contains("Rejected") ? "Farmer verification rejected." : "Waiting for Agriculture Officer approval." });
                }
                catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException || ex is InvalidOperationException)
                {
                    return StatusCode(503, new { message = "Verification service unavailable. Try again later." });
                }
            }

            return Ok(CreateLoginResponse(farmer));
        }

        private object CreateLoginResponse(Farmer farmer)
        {
            var jwt = _configuration.GetSection("Jwt");
            var key = jwt["Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured.");
            var expiresAt = DateTime.UtcNow.AddMinutes(jwt.GetValue("ExpireMinutes", 60));
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, farmer.FarmerId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, farmer.Email),
                new Claim(ClaimTypes.Name, farmer.FullName),
                new Claim(ClaimTypes.Role, "Farmer"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(jwt["Issuer"], jwt["Audience"], claims,
                expires: expiresAt, signingCredentials: credentials);

            return new { AccessToken = new JwtSecurityTokenHandler().WriteToken(token), ExpiresAtUtc = expiresAt };
        }
    }
}
