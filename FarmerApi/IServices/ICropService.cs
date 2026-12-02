using FarmerApi.DTOs;

namespace FarmerApi.IServices
{
    public interface ICropService
    {
        Task<CropResponseDto> CreateCrop(CropCreateDto crop);
        Task<List<CropResponseDto>> GetAllCrops();
        Task<CropResponseDto?> GetCropById(int id);
    }
}
