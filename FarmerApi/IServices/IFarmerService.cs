using FarmerApi.DTOs;

namespace FarmerApi.IServices
{
    public interface IFarmerService
    {
        // Farmer Registration
        Task<FarmerResponseDto> RegisterFarmer(FarmerRegisterDto farmer);

        // Get All Farmer Details
        Task<List<FarmerResponseDto>> GetAllFarmers();

        // Get Farmer Details by ID
        Task<FarmerResponseDto?> GetFarmerById(int id);

        // Update Farmer Profile (Address and Phone Number)
        Task<FarmerResponseDto?> UpdateFarmerProfile(int id, FarmerUpdateDto updateDto);

        // Farmer Dashboard
        Task<FarmerDashboardDto?> GetFarmerDashboard(int farmerId);
    }
}