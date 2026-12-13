using System.ComponentModel.DataAnnotations;

namespace AgriSupplierApi.Entities
{
    public class Quotation
    {
        public int QuotationId { get; set; }

        [Required]
        public int RequestId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int AvailableStock { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }
    }
}