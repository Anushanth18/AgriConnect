namespace AgriSupplierApi.DTOs.Dashboard
{
    public class SupplierDashboardDto
    {
        public int TotalProducts { get; set; }

        public int TotalStock { get; set; }

        public int TotalQuotations { get; set; }

        public int PendingQuotations { get; set; }

        public int AcceptedQuotations { get; set; }
    }
}