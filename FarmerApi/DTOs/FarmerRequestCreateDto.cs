namespace FarmerApi.DTOs
{
    public class FarmerRequestCreateDto
    {
        public int FarmerId { get; set; }
        public int CropId { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public string RequesterContact { get; set; } = string.Empty;
        public decimal RequestedQuantity { get; set; }
    }
} 