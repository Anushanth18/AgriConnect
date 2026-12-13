using AgriSupplierApi.Data;
using Microsoft.EntityFrameworkCore;
using AgriSupplierApi.IServices;
using AgriSupplierApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"]
    ?? throw new InvalidOperationException("Jwt:Key is not configured.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<ISupplierService, SupplierService>();

builder.Services.AddScoped<IInventoryService, InventoryService>();

builder.Services.AddHttpClient<ISupplierRequestService, SupplierRequestService>(
    client =>
    {
        client.BaseAddress = new Uri(
            builder.Configuration["FarmerApi:BaseUrl"]!);
    });

builder.Services.AddScoped<IQuotationService, QuotationService>();

builder.Services.AddHttpClient<IDeliveryService, DeliveryService>(
    client =>
    {
        client.BaseAddress = new Uri(
            builder.Configuration["FarmerApi:BaseUrl"]!);
    });
builder.Services.AddScoped<
    ISupplierDashboardService,
    SupplierDashboardService>();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        var bearerScheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Enter: Bearer {your JWT token}"
        };

        document.Components.SecuritySchemes["Bearer"] = bearerScheme;

        document.Security ??= new List<OpenApiSecurityRequirement>();
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] =
                new List<string>()
        });

        return Task.CompletedTask;
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .SetIsOriginAllowed(origin => origin.StartsWith("http://localhost:") || origin.StartsWith("http://127.0.0.1:"))
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddScoped<Microsoft.AspNetCore.Identity.IPasswordHasher<AgriSupplierApi.Entities.Supplier>, Microsoft.AspNetCore.Identity.PasswordHasher<AgriSupplierApi.Entities.Supplier>>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();