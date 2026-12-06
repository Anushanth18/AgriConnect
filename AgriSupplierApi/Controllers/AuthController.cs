using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgriSupplierApi.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AgriSupplierApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login(LoginRequestDto request)
        {
            var configuredPassword = _configuration[
                $"DevelopmentUsers:{request.UserId}:Password"];

            if (string.IsNullOrWhiteSpace(configuredPassword) ||
                !string.Equals(configuredPassword, request.Password,
                    StringComparison.Ordinal))
            {
                return Unauthorized("Invalid user ID or password.");
            }

            var jwt = _configuration.GetSection("Jwt");
            var key = jwt["Key"];

            if (string.IsNullOrWhiteSpace(key))
                return StatusCode(500, "JWT key is not configured.");

            var expiresAtUtc = DateTime.UtcNow.AddMinutes(
                jwt.GetValue("ExpireMinutes", 60));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, request.UserId),
                new Claim(ClaimTypes.NameIdentifier, request.UserId),
                new Claim(ClaimTypes.Name, request.UserId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var signingKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

            var credentials = new SigningCredentials(
                signingKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAtUtc,
                signingCredentials: credentials);

            var response = new LoginResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAtUtc = expiresAtUtc
            };

            return Ok(response);
        }
    }
}
