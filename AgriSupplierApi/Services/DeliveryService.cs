using System.Net.Http.Json;
using AgriSupplierApi.DTOs.Delivery;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Services
{
    public class DeliveryService : IDeliveryService
    {
        private readonly HttpClient _httpClient;

        public DeliveryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> UpdateDeliveryStatus(
            int deliveryId,
            DeliveryStatusUpdateDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/Deliveries/{deliveryId}/status",
                dto);

            return response.IsSuccessStatusCode;
        }
    }
}