using System.Net.Http.Json;
using System.Text.Json;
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
                using var response = await _httpClient.GetAsync("api/FarmerRequest");
                if (!response.IsSuccessStatusCode)
                    return new List<SupplierRequestResponseDto>();

                using var document = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());
                var root = document.RootElement;
                if (root.ValueKind != JsonValueKind.Array)
                    return new List<SupplierRequestResponseDto>();

                var result = new List<SupplierRequestResponseDto>();
                foreach (var item in root.EnumerateArray())
                {
                    var cropId = GetInt(item, "cropId", "CropId");
                    var productName = GetString(item, "itemName", "ItemName") ?? "";

                    if (cropId > 0 && string.IsNullOrWhiteSpace(productName))
                    {
                        try
                        {
                            using var cropResponse = await _httpClient.GetAsync($"api/Crop/{cropId}");
                            if (cropResponse.IsSuccessStatusCode)
                            {
                                using var cropDocument = JsonDocument.Parse(await cropResponse.Content.ReadAsStreamAsync());
                                productName = GetString(cropDocument.RootElement, "cropName", "CropName") ?? "";
                            }
                        }
                        catch { }
                    }

                    result.Add(new SupplierRequestResponseDto
                    {
                        RequestId = GetInt(item, "requestId", "RequestId"),
                        ProductName = productName,
                        Quantity = Convert.ToInt32(GetDecimal(item, "requestedQuantity", "RequestedQuantity")),
                        Description = GetString(item, "description", "Description") ?? "",
                        FarmerName = GetString(item, "requesterName", "RequesterName") ?? "",
                        RequestedAt = GetDate(item, "requestDate", "RequestDate"),
                        Status = GetString(item, "status", "Status") ?? ""
                    });
                }

                return result;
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

        private static int GetInt(JsonElement element, params string[] names)
        {
            foreach (var name in names)
                if (element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number)
                    return value.TryGetInt32(out var result) ? result : 0;
            return 0;
        }

        private static decimal GetDecimal(JsonElement element, params string[] names)
        {
            foreach (var name in names)
                if (element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number)
                    return value.TryGetDecimal(out var result) ? result : 0;
            return 0;
        }

        private static string? GetString(JsonElement element, params string[] names)
        {
            foreach (var name in names)
                if (element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
                    return value.GetString();
            return null;
        }

        private static DateTime GetDate(JsonElement element, params string[] names)
        {
            foreach (var name in names)
                if (element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
                    return value.TryGetDateTime(out var result) ? result : DateTime.MinValue;
            return DateTime.MinValue;
        }
    }
}