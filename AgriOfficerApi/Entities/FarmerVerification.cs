namespace AgriOfficerApi.Entities;

public class FarmerVerification
{
    public Guid? RegistrationKey { get; set; }

    public int Id { get; set; }

    public int FarmerId { get; set; }

    public string FarmerName { get; set; } = "";

    public string Email { get; set; } = "";

    public string Address { get; set; } = "";

    public string DocumentReference { get; set; } = "";

    public string Status { get; set; } = VerificationStatuses.Pending;

    public string OfficerComments { get; set; } = "";

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReviewedAt { get; set; }
}