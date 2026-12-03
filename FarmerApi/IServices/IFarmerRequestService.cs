using FarmerApi.DTOs;

namespace FarmerApi.IServices
{
    public interface IFarmerRequestService
    {
        Task<FarmerRequestResponseDto> CreateRequest(FarmerRequestCreateDto request);
        Task<List<FarmerRequestResponseDto>> GetAllRequests();
        Task<FarmerRequestResponseDto?> GetRequestById(int id);
        Task<FarmerRequestResponseDto?> ConfirmRequest(int id); 
    }
} 
