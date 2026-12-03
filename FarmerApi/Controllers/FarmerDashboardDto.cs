namespace FarmerApi.DTOs
{
    public class FarmerDashboardDto
    {
        public int FarmerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int TotalCrops { get; set; }
        public int TotalRequests { get; set; }
        public int ConfirmedRequests { get; set; }
        public int PendingRequests { get; set; }
    }
}
