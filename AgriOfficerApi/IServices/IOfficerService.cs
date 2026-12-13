using AgriOfficerApi.DTOs;
using AgriOfficerApi.Entities;

namespace AgriOfficerApi.IServices;

public interface IOfficerService
{
    Task<FarmerVerification> CreateVerification(CreateVerificationDto dto);

    Task<List<FarmerVerification>> GetVerifications();

    Task<FarmerVerification?> GetVerification(int id);

    Task<bool> ReviewVerification(int id, ReviewVerificationDto dto);

    Task<ComplianceRecord> CreateCompliance(CreateComplianceDto dto);

    Task<List<ComplianceRecord>> GetComplianceRecords();

    Task<bool> UpdateCompliance(int id, UpdateComplianceDto dto);

    Task<Recommendation> CreateRecommendation(CreateRecommendationDto dto);

    Task<List<Recommendation>> GetRecommendations();

    Task<List<VerificationRecord>> GetVerificationRecords();

    Task<object> GetDashboard();
}