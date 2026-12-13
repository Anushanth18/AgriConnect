namespace AgriSupplierApi.DTOs.Quotation
{
    public class QuotationResponseDto
    {
        public int SupplierId { get; set; }
        public int QuotationId { get; set; }

        public int RequestId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public int AvailableStock { get; set; }

        public DateTime? EstimatedDeliveryDate { get; set; }

        public string SupplierUserId { get; set; } = string.Empty;
    }
}