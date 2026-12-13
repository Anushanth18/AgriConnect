namespace AgriOfficerApi.DTOs;

public class SupplyWorkflowReviewDto
{
    public int FarmerId { get; set; }
    public int? QuotationId { get; set; }
    public string Status { get; set; } = "Pending";
    public string OfficerName { get; set; } = "";
    public string Comments { get; set; } = "";
}
