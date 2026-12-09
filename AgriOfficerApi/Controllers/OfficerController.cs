using AgriOfficerApi.DTOs;
using AgriOfficerApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriOfficerApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class OfficerController : ControllerBase
{
    private readonly IOfficerService _service;

    public OfficerController(IOfficerService service)
    {
        _service = service;
    }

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
}