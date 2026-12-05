namespace AdminApi.DTOs
{
    public class AnalyticsDto
    {
        public int TotalFarmers { get; set; }
        public int TotalSuppliers { get; set; }
        public int TotalOfficers { get; set; }
        public int TotalUserAccounts { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }
    }
}
