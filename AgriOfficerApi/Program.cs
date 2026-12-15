using AgriOfficerApi.Data;
using AgriOfficerApi.Entities;
using AgriOfficerApi.IServices;
using AgriOfficerApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5100");

builder.Services.AddControllers();
builder.Services.AddHttpClient();

var officerConnection = builder.Configuration.GetConnectionString("OfficerConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'OfficerConnection' is not configured. " +
        "Set the ConnectionStrings__OfficerConnection environment variable.");

var jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT configuration is missing.");

if (string.IsNullOrWhiteSpace(jwtOptions.Issuer) ||
    string.IsNullOrWhiteSpace(jwtOptions.Audience) ||
    string.IsNullOrWhiteSpace(jwtOptions.SigningKey) ||
    Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) < 32 ||
    jwtOptions.TokenLifetimeMinutes is < 1 or > 60)
{
    throw new InvalidOperationException(
        "Configure Jwt:Issuer, Jwt:Audience, a Jwt:SigningKey of at least " +
        "32 bytes, and Jwt:TokenLifetimeMinutes between 1 and 60.");
}

builder.Services.AddDbContext<OfficerDbContext>(options =>
    options.UseSqlServer(officerConnection));

builder.Services.AddScoped<IOfficerService, OfficerService>();
builder.Services.AddScoped<IOfficerAuthService, OfficerAuthService>();
builder.Services.AddScoped<IOfficerAccountProvisioner, OfficerAccountProvisioner>();
builder.Services.AddScoped<IPasswordHasher<OfficerAccount>, PasswordHasher<OfficerAccount>>();
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidateLifetime = true,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .SetIsOriginAllowed(origin => origin.StartsWith("http://localhost:") || origin.StartsWith("http://127.0.0.1:"))
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

if (args.Length == 1 && args[0] == "--provision-officer")
{
    await using var scope = app.Services.CreateAsyncScope();
    var provisioner = scope.ServiceProvider
        .GetRequiredService<IOfficerAccountProvisioner>();
    await provisioner.ProvisionConfiguredAccountAsync();
    return;
}

app.MapOpenApi();

app.MapScalarApiReference();

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();