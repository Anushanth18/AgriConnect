namespace AgriOfficerApi.Entities;

public class VerificationRecord
{
    public int Id { get; set; }

    public int VerificationId { get; set; }

    public int FarmerId { get; set; }

    public string PreviousStatus { get; set; } = "";

    public string NewStatus { get; set; } = "";

    public string OfficerName { get; set; } = "";

    public string Comments { get; set; } = "";

    public DateTime ActionDate { get; set; } = DateTime.UtcNow;

    public FarmerVerification? Verification { get; set; }
}