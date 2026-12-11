namespace FarmerApi.DTOs
{
    public class FarmerRequestResponseDto
    {
        public int RequestId { get; set; }
        public int FarmerId { get; set; }
        public int CropId { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public string RequesterContact { get; set; } = string.Empty;
        public decimal RequestedQuantity { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string DeliveryLocation { get; set; } = string.Empty;
        public DateTime? PreferredDeliveryDate { get; set; }
        public int? SelectedSupplierId { get; set; }
        public int? SelectedQuotationId { get; set; }
    }
}
