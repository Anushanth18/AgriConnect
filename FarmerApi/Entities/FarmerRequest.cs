using System.ComponentModel.DataAnnotations;

namespace FarmerApi.Entities
{
    public class FarmerRequest
    {
        [Key]
        public int RequestId { get; set; }

        public int FarmerId { get; set; }
        public Farmer? Farmer { get; set; }

        public int CropId { get; set; }
        public Crop? Crop { get; set; }

        public string RequesterName { get; set; } = string.Empty;
        public string RequesterContact { get; set; } = string.Empty;

        public decimal RequestedQuantity { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Pending";

        public string ItemName { get; set; } = string.Empty;
        public string DeliveryLocation { get; set; } = string.Empty;
        public DateTime? PreferredDeliveryDate { get; set; }
        public int? SelectedSupplierId { get; set; }
        public int? SelectedQuotationId { get; set; }
    }
}