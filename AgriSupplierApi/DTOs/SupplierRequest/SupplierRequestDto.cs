namespace AgriSupplierApi.DTOs.SupplierRequest
{
    public class SupplierRequestResponseDto
    {
        public int RequestId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string Description { get; set; } = string.Empty;

        public string FarmerName { get; set; } = string.Empty;

        public DateTime RequestedAt { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}