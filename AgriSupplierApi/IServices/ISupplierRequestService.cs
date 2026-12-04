using AgriSupplierApi.DTOs.SupplierRequest;

namespace AgriSupplierApi.IServices
{
    public interface ISupplierRequestService
    {
        Task<List<SupplierRequestResponseDto>> GetAllRequests();
    }
}