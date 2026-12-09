using System.ComponentModel.DataAnnotations;

namespace AgriSupplierApi.DTOs.Quotation
{
    public class QuotationCreateDto
    {
        [Required]
        public int RequestId { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        public string Message { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int AvailableStock { get; set; }

        public DateTime? EstimatedDeliveryDate { get; set; }
    }
}