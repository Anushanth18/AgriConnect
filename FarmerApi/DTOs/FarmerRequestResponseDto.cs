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
    }
} 
