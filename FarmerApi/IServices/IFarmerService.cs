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

        // Farmer Dashboard
        Task<FarmerDashboardDto?> GetFarmerDashboard(int farmerId);
    }
}