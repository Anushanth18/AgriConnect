using System.Net.Http.Json;
using System.Text.Json;
using AgriSupplierApi.DTOs.SupplierRequest;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Services
{
    public class SupplierRequestService : ISupplierRequestService
    {
        private readonly HttpClient _httpClient;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public SupplierRequestService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Retrieve approved requests from the Farmer API
        public async Task<List<SupplierRequestResponseDto>> GetAllRequests()
        {
            using var response = await _httpClient.GetAsync(
                "api/FarmerRequest");

            response.EnsureSuccessStatusCode();

            var requests = await response.Content
                .ReadFromJsonAsync<List<FarmerRequestData>>(
                    JsonOptions);

            if (requests == null)
            {
                return new List<SupplierRequestResponseDto>();
            }

            return requests
                .Where(request => string.Equals(
                    request.Status,
                    "Approved",
                    StringComparison.OrdinalIgnoreCase))
                .Select(MapToResponse)
                .OrderByDescending(request => request.RequestedAt)
                .ToList();
        }

        // Convert farmer request data into supplier response
        private static SupplierRequestResponseDto MapToResponse(
            FarmerRequestData request)
        {
            string productName = request.ItemName ?? "";

            if (string.IsNullOrWhiteSpace(productName))
            {
                productName =
                    $"Unspecified item (Crop ID: {request.CropId})";
            }

            string location = request.DeliveryLocation ?? "";

            string preferredDate =
                request.PreferredDeliveryDate ?? "";

            return new SupplierRequestResponseDto
            {
                RequestId = request.RequestId,

                ProductName = productName,

                Quantity = Convert.ToInt32(
                    request.RequestedQuantity),

                Description =
                    $"Location: {location}. Preferred date: {preferredDate}",

                FarmerName = request.RequesterName ?? "",

                RequestedAt = request.RequestDate
                    ?? DateTime.MinValue,

                Status = request.Status ?? ""
            };
        }

        // Farmer API response model
        private sealed class FarmerRequestData
        {
            public int RequestId { get; set; }

            public int CropId { get; set; }

            public string? ItemName { get; set; }

            public decimal RequestedQuantity { get; set; }

            public string? DeliveryLocation { get; set; }

            public string? PreferredDeliveryDate { get; set; }

            public string? RequesterName { get; set; }

            public DateTime? RequestDate { get; set; }

            public string? Status { get; set; }
        }
    }
}