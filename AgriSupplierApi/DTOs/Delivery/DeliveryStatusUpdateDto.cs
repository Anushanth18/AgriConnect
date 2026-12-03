using System.ComponentModel.DataAnnotations;

namespace AgriSupplierApi.DTOs.Delivery
{
    public class DeliveryStatusUpdateDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}