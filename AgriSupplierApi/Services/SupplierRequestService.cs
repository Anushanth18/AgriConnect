using System.Net.Http.Json;
using AgriSupplierApi.DTOs.SupplierRequest;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Services
{
    public class SupplierRequestService : ISupplierRequestService
    {
        private readonly HttpClient _httpClient;

        public SupplierRequestService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<SupplierRequestResponseDto>> GetAllRequests()
        {
            try
            {
                var requests = await _httpClient
                    .GetFromJsonAsync<List<SupplierRequestResponseDto>>(
                        "api/FarmerRequests");

                return requests ?? new List<SupplierRequestResponseDto>();
            }
            catch (HttpRequestException)
            {
                return new List<SupplierRequestResponseDto>();
            }
            catch (TaskCanceledException)
            {
                return new List<SupplierRequestResponseDto>();
            }
        }
    }
}