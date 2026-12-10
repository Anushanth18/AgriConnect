using AgriSupplierApi.DTOs.Delivery;
using AgriSupplierApi.Entities;

namespace AgriSupplierApi.IServices
{
    public interface IDeliveryService
    {
        Task<List<DeliveryRecord>> GetDeliveries();

        Task<bool> UpdateDeliveryStatus(
            int deliveryId,
            DeliveryStatusUpdateDto dto);
    }
}