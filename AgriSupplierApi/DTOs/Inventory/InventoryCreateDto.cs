using System.ComponentModel.DataAnnotations;

namespace AgriSupplierApi.DTOs.Inventory
{
    public class InventoryCreateDto
    {
        [Required]
        public string ProductName { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}