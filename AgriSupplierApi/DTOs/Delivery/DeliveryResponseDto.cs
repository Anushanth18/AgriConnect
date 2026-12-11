namespace AgriSupplierApi.DTOs.Delivery
{
    public class DeliveryResponseDto
    {
        public int DeliveryId { get; set; }

        public int OrderId { get; set; }

        public int FarmerId { get; set; }

        public int SupplierId { get; set; }

        public int QuotationId { get; set; }

        public string ProductName { get; set; } = "";

        public decimal Quantity { get; set; }

        public string FarmerName { get; set; } = "";

        public string DeliveryLocation { get; set; } = "";

        public DateTime? PreferredDeliveryDate { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime UpdatedAt { get; set; }
    }
}