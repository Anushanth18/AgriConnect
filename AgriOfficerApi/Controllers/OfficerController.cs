using AgriOfficerApi.Data;
using AgriOfficerApi.DTOs;
using AgriOfficerApi.Entities;
using AgriOfficerApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace AgriOfficerApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class OfficerController : ControllerBase
{
    private readonly IOfficerService _service;
    private readonly OfficerDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public OfficerController(
        IOfficerService service,
        OfficerDbContext context,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _service = service;
        _context = context;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    private string FarmerApiBaseUrl => _configuration["FarmerApi:BaseUrl"] ?? "http://localhost:5183/";
    private string SupplierApiBaseUrl => _configuration["SupplierApi:BaseUrl"] ?? "http://localhost:5093/";

    // FARMER VERIFICATION

    [HttpPost("verification")]
    public async Task<IActionResult> CreateVerification(
        CreateVerificationDto dto)
    {
        if (dto.FarmerId <= 0 ||
            string.IsNullOrWhiteSpace(dto.FarmerName) ||
            string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest("Enter valid farmer details.");

        var result = await _service.CreateVerification(dto);

        return Ok(result);
    }

    [HttpGet("verifications")]
    public async Task<IActionResult> GetVerifications()
    {
        return Ok(await _service.GetVerifications());
    }

    [HttpGet("verification/{id}")]
    public async Task<IActionResult> GetVerification(int id)
    {
        var result = await _service.GetVerification(id);

        if (result == null)
            return NotFound("Verification not found.");

        return Ok(result);
    }

    [HttpPut("verification/{id}/review")]
    public async Task<IActionResult> ReviewVerification(
        int id, ReviewVerificationDto dto)
    {
        try
        {
            var result = await _service.ReviewVerification(id, dto);

            if (!result)
                return NotFound("Verification not found.");

            return Ok("Farmer verification reviewed successfully.");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // COMPLIANCE MONITORING

    [HttpPost("compliance")]
    public async Task<IActionResult> CreateCompliance(
        CreateComplianceDto dto)
    {
        if (dto.FarmerId <= 0 ||
            string.IsNullOrWhiteSpace(dto.Category) ||
            string.IsNullOrWhiteSpace(dto.Description))
            return BadRequest("Enter valid compliance details.");

        var result = await _service.CreateCompliance(dto);

        return Ok(result);
    }

    [HttpGet("compliance")]
    public async Task<IActionResult> GetCompliance()
    {
        return Ok(await _service.GetComplianceRecords());
    }

    [HttpPut("compliance/{id}")]
    public async Task<IActionResult> UpdateCompliance(
        int id, UpdateComplianceDto dto)
    {
        try
        {
            var result = await _service.UpdateCompliance(id, dto);

            if (!result)
                return NotFound("Compliance record not found.");

            return Ok("Compliance status updated successfully.");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // AGRICULTURAL RECOMMENDATIONS

    [HttpPost("recommendations")]
    public async Task<IActionResult> CreateRecommendation(
        CreateRecommendationDto dto)
    {
        if (dto.FarmerId <= 0 ||
            string.IsNullOrWhiteSpace(dto.Message))
            return BadRequest("Enter valid recommendation details.");

        var result = await _service.CreateRecommendation(dto);

        return Ok(result);
    }

    [HttpGet("recommendations")]
    public async Task<IActionResult> GetRecommendations()
    {
        return Ok(await _service.GetRecommendations());
    }

    // VERIFICATION RECORDS

    [HttpGet("verification-records")]
    public async Task<IActionResult> GetVerificationRecords()
    {
        return Ok(await _service.GetVerificationRecords());
    }

    // OFFICER DASHBOARD

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        return Ok(await _service.GetDashboard());
    }

    // SUPPLY REQUESTS AND QUOTATIONS

    [HttpPut("supply-request/{id}/review")]
    public async Task<IActionResult> ReviewSupplyRequest(int id, SupplyWorkflowReviewDto dto)
    {
        if (!new[] { "Approved", "Rejected", "UnderReview" }.Contains(dto.Status))
            return BadRequest("Status must be Approved, Rejected or UnderReview.");

        var review = new SupplyWorkflowReview
        {
            ReviewType = "SupplyRequest",
            ReferenceId = id,
            FarmerId = dto.FarmerId,
            QuotationId = dto.QuotationId,
            Status = dto.Status,
            OfficerName = dto.OfficerName,
            Comments = dto.Comments
        };

        // Also update the FarmerRequest status in FarmerApi so it leaves the pending list
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(FarmerApiBaseUrl.TrimEnd('/') + "/");
            var payload = JsonSerializer.Serialize(dto.Status);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var resp = await client.PutAsync($"api/FarmerRequest/{id}/status", content);
            if (!resp.IsSuccessStatusCode)
            {
                return StatusCode(502, "Farmer API rejected the review: " + await resp.Content.ReadAsStringAsync());
            }
        }
        catch
        {
            return StatusCode(503, "Target API unavailable. Retry the review.");
        }

        _context.SupplyWorkflowReviews.Add(review);
        await _context.SaveChangesAsync();
        return Ok(review);
    }

    [HttpPut("quotation/{id}/review")]
    public async Task<IActionResult> ReviewQuotation(int id, SupplyWorkflowReviewDto dto)
    {
        if (!new[] { "Approved", "Rejected", "UnderReview" }.Contains(dto.Status))
            return BadRequest("Status must be Approved, Rejected or UnderReview.");

        var review = new SupplyWorkflowReview
        {
            ReviewType = "Quotation",
            ReferenceId = id,
            QuotationId = id,
            FarmerId = dto.FarmerId,
            Status = dto.Status,
            OfficerName = dto.OfficerName,
            Comments = dto.Comments
        };

        // Also update the Quotation status in SupplierApi so it leaves the pending list
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(SupplierApiBaseUrl.TrimEnd('/') + "/");
            var payload = JsonSerializer.Serialize(dto.Status);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var resp = await client.PutAsync($"api/Quotations/{id}/status", content);
            if (!resp.IsSuccessStatusCode)
            {
                return StatusCode(502, "Supplier API rejected the review: " + await resp.Content.ReadAsStringAsync());
            }
        }
        catch
        {
            return StatusCode(503, "Target API unavailable. Retry the review.");
        }

        _context.SupplyWorkflowReviews.Add(review);
        await _context.SaveChangesAsync();
        return Ok(review);
    }

    [HttpGet("supply-workflow-reviews")]
    public async Task<IActionResult> GetSupplyWorkflowReviews()
    {
        return Ok(await _context.SupplyWorkflowReviews
            .OrderByDescending(r => r.ReviewedAt)
            .ToListAsync());
    }
}