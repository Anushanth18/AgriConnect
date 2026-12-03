namespace AgriOfficerApi.DTOs;

public class CreateVerificationDto
{
    public int FarmerId { get; set; }
    public string FarmerName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public string DocumentReference { get; set; } = "";
}

public class ReviewVerificationDto
{
    public string Status { get; set; } = "";
    public string OfficerName { get; set; } = "";
    public string Comments { get; set; } = "";
}

public class CreateComplianceDto
{
    public int FarmerId { get; set; }
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public string OfficerName { get; set; } = "";
}

public class UpdateComplianceDto
{
    public string Status { get; set; } = "";
}

public class CreateRecommendationDto
{
    public int FarmerId { get; set; }
    public string CropName { get; set; } = "";
    public string Category { get; set; } = "";
    public string Message { get; set; } = "";
    public string OfficerName { get; set; } = "";
}