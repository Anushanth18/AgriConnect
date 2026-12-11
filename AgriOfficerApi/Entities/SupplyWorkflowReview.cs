namespace AgriOfficerApi.Entities;

public class SupplyWorkflowReview
{
    public int Id { get; set; }
    public string ReviewType { get; set; } = "SupplyRequest";
    public int ReferenceId { get; set; }
    public int FarmerId { get; set; }
    public int? QuotationId { get; set; }
    public string Status { get; set; } = "Pending";
    public string OfficerName { get; set; } = "";
    public string Comments { get; set; } = "";
    public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
}
