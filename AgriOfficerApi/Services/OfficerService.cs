using AgriOfficerApi.Data;
using AgriOfficerApi.DTOs;
using AgriOfficerApi.Entities;
using AgriOfficerApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriOfficerApi.Services;

public class OfficerService : IOfficerService
{
    private readonly OfficerDbContext _context;

    private readonly IConfiguration _configuration;

    public OfficerService(OfficerDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public sealed class PendingFarmer
    {
        public int FarmerId { get; set; }
        public Guid VerificationKey { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
    }

    private async Task SyncRegistrations()
    {
        var connection = _configuration.GetConnectionString("FarmerVerificationConnection")
            ?? throw new InvalidOperationException("Farmer verification connection is missing.");
        var options = new DbContextOptionsBuilder<DbContext>().UseSqlServer(connection).Options;
        await using var farmerDb = new DbContext(options);
        var farmers = await farmerDb.Database.SqlQueryRaw<PendingFarmer>(
            "SELECT FarmerId, VerificationKey, FullName, Email, Address FROM dbo.Farmers WHERE VerificationKey IS NOT NULL").ToListAsync();
        foreach (var farmer in farmers)
        {
            if (await _context.FarmerVerifications.AnyAsync(v => v.RegistrationKey == farmer.VerificationKey))
                continue;
            var verification = new FarmerVerification
            {
                RegistrationKey = farmer.VerificationKey,
                FarmerId = farmer.FarmerId,
                FarmerName = farmer.FullName,
                Email = farmer.Email,
                Address = farmer.Address ?? "",
                Status = VerificationStatuses.Pending
            };
            _context.FarmerVerifications.Add(verification);
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException sql && sql.Number is 2601 or 2627)
            {
                _context.Entry(verification).State = EntityState.Detached;
            }
        }
    }

    // Farmer verification
    public async Task<FarmerVerification> CreateVerification(
        CreateVerificationDto dto)
    {
        var verification = new FarmerVerification
        {
            FarmerId = dto.FarmerId,
            FarmerName = dto.FarmerName,
            Email = dto.Email,
            Address = dto.Address,
            DocumentReference = dto.DocumentReference,
            Status = VerificationStatuses.Pending
        };

        _context.FarmerVerifications.Add(verification);
        await _context.SaveChangesAsync();

        return verification;
    }

    public async Task<List<FarmerVerification>> GetVerifications()
    {
        await SyncRegistrations();
        return await _context.FarmerVerifications
            .OrderByDescending(v => v.SubmittedAt)
            .ToListAsync();
    }

    public async Task<FarmerVerification?> GetVerification(int id)
    {
        return await _context.FarmerVerifications.FindAsync(id);
    }

    public async Task<bool> ReviewVerification(
        int id, ReviewVerificationDto dto)
    {
        var verification = await _context.FarmerVerifications.FindAsync(id);

        if (verification == null)
            return false;

        var newStatus = dto.Status.Trim();

        if (newStatus != VerificationStatuses.Approved &&
            newStatus != VerificationStatuses.Rejected)
            throw new ArgumentException(
                "Status must be Approved or Rejected.");

        if (verification.Status == newStatus)
            return true;

        if (verification.Status != VerificationStatuses.Pending)
            throw new InvalidOperationException(
                "This verification has already been reviewed.");

        var previousStatus = verification.Status;

        verification.Status = newStatus;
        verification.OfficerComments = dto.Comments;
        verification.ReviewedAt = DateTime.UtcNow;

        var record = new VerificationRecord
        {
            VerificationId = verification.Id,
            FarmerId = verification.FarmerId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            OfficerName = dto.OfficerName,
            Comments = dto.Comments
        };

        _context.VerificationRecords.Add(record);

        await _context.SaveChangesAsync();

        return true;
    }

    // Compliance monitoring
    public async Task<ComplianceRecord> CreateCompliance(
        CreateComplianceDto dto)
    {
        var compliance = new ComplianceRecord
        {
            FarmerId = dto.FarmerId,
            Category = dto.Category,
            Description = dto.Description,
            OfficerName = dto.OfficerName,
            Status = ComplianceStatuses.Open
        };

        _context.ComplianceRecords.Add(compliance);
        await _context.SaveChangesAsync();

        return compliance;
    }

    public async Task<List<ComplianceRecord>> GetComplianceRecords()
    {
        return await _context.ComplianceRecords
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> UpdateCompliance(
        int id, UpdateComplianceDto dto)
    {
        var compliance = await _context.ComplianceRecords.FindAsync(id);

        if (compliance == null)
            return false;

        if (dto.Status != ComplianceStatuses.Open &&
            dto.Status != ComplianceStatuses.UnderReview &&
            dto.Status != ComplianceStatuses.Resolved)
        {
            throw new ArgumentException(
                "Status must be Open, UnderReview or Resolved.");
        }

        compliance.Status = dto.Status;

        compliance.ResolvedAt =
            dto.Status == ComplianceStatuses.Resolved ? DateTime.UtcNow : null;

        await _context.SaveChangesAsync();

        return true;
    }

    // Agricultural recommendations
    public async Task<Recommendation> CreateRecommendation(
        CreateRecommendationDto dto)
    {
        var recommendation = new Recommendation
        {
            FarmerId = dto.FarmerId,
            CropName = dto.CropName,
            Category = dto.Category,
            Message = dto.Message,
            OfficerName = dto.OfficerName
        };

        _context.Recommendations.Add(recommendation);
        await _context.SaveChangesAsync();

        return recommendation;
    }

    public async Task<List<Recommendation>> GetRecommendations()
    {
        return await _context.Recommendations
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    // Verification history
    public async Task<List<VerificationRecord>> GetVerificationRecords()
    {
        return await _context.VerificationRecords
            .OrderByDescending(v => v.ActionDate)
            .ToListAsync();
    }

    // Officer dashboard
    public async Task<object> GetDashboard()
    {
        await SyncRegistrations();
        var totalFarmers = await _context.FarmerVerifications.CountAsync();

        var pending = await _context.FarmerVerifications
            .CountAsync(v => v.Status == VerificationStatuses.Pending);

        var approved = await _context.FarmerVerifications
            .CountAsync(v => v.Status == VerificationStatuses.Approved);

        var rejected = await _context.FarmerVerifications
            .CountAsync(v => v.Status == VerificationStatuses.Rejected);

        var openCompliance = await _context.ComplianceRecords
            .CountAsync(c => c.Status == ComplianceStatuses.Open);

        var totalRecommendations = await _context.Recommendations.CountAsync();

        return new
        {
            TotalFarmers = totalFarmers,
            PendingVerifications = pending,
            ApprovedVerifications = approved,
            RejectedVerifications = rejected,
            OpenComplianceIssues = openCompliance,
            TotalRecommendations = totalRecommendations
        };
    }
}