using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgriOfficerApi.Data;
using AgriOfficerApi.DTOs;
using AgriOfficerApi.Entities;
using AgriOfficerApi.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AgriOfficerApi.Services;

public class OfficerAuthService : IOfficerAuthService
{
    private readonly OfficerDbContext _context;
    private readonly IPasswordHasher<OfficerAccount> _passwordHasher;
    private readonly JwtOptions _jwtOptions;

    public OfficerAuthService(
        OfficerDbContext context,
        IPasswordHasher<OfficerAccount> passwordHasher,
        IOptions<JwtOptions> jwtOptions)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<OfficerTokenDto?> LoginAsync(OfficerLoginDto dto)
    {
        var email = dto.Email.Trim().ToUpperInvariant();
        var officer = await _context.OfficerAccounts
            .SingleOrDefaultAsync(account => account.Email == email);

        if (officer is null || !officer.IsActive)
            return null;

        var passwordVerification = _passwordHasher.VerifyHashedPassword(
            officer,
            officer.PasswordHash,
            dto.Password);

        if (passwordVerification == PasswordVerificationResult.Failed)
            return null;

        if (passwordVerification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            officer.PasswordHash = _passwordHasher.HashPassword(
                officer,
                dto.Password);
            await _context.SaveChangesAsync();
        }

        var expiresAt = DateTime.UtcNow.AddMinutes(
            _jwtOptions.TokenLifetimeMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, officer.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, officer.Email),
            new Claim(ClaimTypes.Role, "Officer"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.SigningKey));
        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new OfficerTokenDto
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAtUtc = expiresAt
        };
    }
}
