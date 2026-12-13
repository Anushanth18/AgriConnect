using AgriSupplierApi.DTOs.SupplierRequest;

namespace AgriSupplierApi.IServices
{
    public interface ISupplierRequestService
    {
        /// <summary>
        /// Retrieves farmer supply requests approved
        /// by the agriculture officer.
        /// </summary>
        /// <returns>
        /// Approved supply requests ordered by request date.
        /// </returns>
        Task<List<SupplierRequestResponseDto>> GetAllRequests();
    }
}