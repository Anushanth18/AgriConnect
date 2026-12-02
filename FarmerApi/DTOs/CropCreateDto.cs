namespace FarmerApi.DTOs
{
    public class CropCreateDto
    {
        public string CropName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public int FarmerId { get; set; }
    }
} 
