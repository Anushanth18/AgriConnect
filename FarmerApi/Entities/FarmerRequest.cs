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
    }
} 