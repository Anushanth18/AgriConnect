using System.ComponentModel.DataAnnotations;

namespace AgriSupplierApi.Entities
{
    public class Inventory
    {
        public int InventoryId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string ProductName { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}