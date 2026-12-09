using System.ComponentModel.DataAnnotations;

namespace AgriSupplierApi.Entities
{
    public class DeliveryRecord
    {
        [Key]
        public int DeliveryId { get; set; }
        public int OrderId { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
