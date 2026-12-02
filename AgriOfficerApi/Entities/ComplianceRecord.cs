namespace AgriOfficerApi.Entities;

public class ComplianceRecord
{
    public int Id { get; set; }

    public int FarmerId { get; set; }

    public string Category { get; set; } = "";

    public string Description { get; set; } = "";

    public string Status { get; set; } = ComplianceStatuses.Open;

    public string OfficerName { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ResolvedAt { get; set; }
}