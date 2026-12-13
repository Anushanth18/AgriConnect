using AgriSupplierApi.DTOs.Delivery;

namespace AgriSupplierApi.IServices
{
    public interface IDeliveryService
    {
        // Get confirmed orders assigned to the supplier
        Task<List<DeliveryResponseDto>> GetMyDeliveries(
            string userId);

        // Get a specific delivery assigned to the supplier
        Task<DeliveryResponseDto?> GetDeliveryById(
            int id,
            string userId);

        // Update the delivery status
        Task<DeliveryResponseDto?> UpdateDeliveryStatus(
            int id,
            string status,
            string userId);
    }
}