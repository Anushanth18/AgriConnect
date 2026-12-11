using FarmerApi.DTOs;

namespace FarmerApi.IServices
{
    public interface ICropService
    {
        Task<CropResponseDto> CreateCrop(CropCreateDto crop);
        Task<List<CropResponseDto>> GetAllCrops();
        Task<CropResponseDto?> GetCropById(int id);
        Task<CropResponseDto?> UpdateCrop(int id, CropUpdateDto updateDto);
        Task<bool> DeleteCrop(int id);
    }
}
