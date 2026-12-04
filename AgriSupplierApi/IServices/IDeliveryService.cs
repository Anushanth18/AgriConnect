using AgriSupplierApi.DTOs.Delivery;

namespace AgriSupplierApi.IServices
{
    public interface IDeliveryService
    {
        Task<bool> UpdateDeliveryStatus(
            int deliveryId,
            DeliveryStatusUpdateDto dto);
    }
}