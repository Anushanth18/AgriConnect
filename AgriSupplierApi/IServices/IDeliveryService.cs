using AgriSupplierApi.DTOs.Delivery;

namespace AgriSupplierApi.IServices
{
    public interface IDeliveryService
    {
        /// <summary>
        /// Retrieves confirmed orders and their delivery details
        /// for the authenticated supplier.
        /// </summary>
        Task<List<DeliveryResponseDto>> GetMyDeliveries(
            string userId);

        /// <summary>
        /// Retrieves a delivery using its farmer request ID
        /// and verifies supplier ownership.
        /// </summary>
        Task<DeliveryResponseDto?> GetDeliveryById(
            int id,
            string userId);

        /// <summary>
        /// Updates the delivery status of an order
        /// belonging to the authenticated supplier.
        /// </summary>
        Task<DeliveryResponseDto?> UpdateDeliveryStatus(
            int id,
            string status,
            string userId);
    }
}