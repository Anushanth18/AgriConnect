namespace AgriSupplierApi.DTOs.Inventory
{
    public class InventoryResponseDto
    {
        public int InventoryId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public string Description { get; set; }
            = string.Empty;
    }
}