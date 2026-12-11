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
            using var response = await _httpClient.GetAsync(
                "api/FarmerRequest");

            response.EnsureSuccessStatusCode();

            using var document = JsonDocument.Parse(
                await response.Content.ReadAsStreamAsync());

            var result = new List<SupplierRequestResponseDto>();

            foreach (var item in document.RootElement.EnumerateArray())
            {
                var status = GetString(item, "status", "Status");

                // Only show approved farmer requests
                if (!string.Equals(
                    status,
                    "Approved",
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var productName = GetString(
                    item, "itemName", "ItemName");

                var cropId = GetInt(item, "cropId", "CropId");

                if (string.IsNullOrWhiteSpace(productName))
                {
                    productName = $"Unspecified item (Crop ID: {cropId})";
                }

                var location = GetString(
                    item, "deliveryLocation", "DeliveryLocation");

                var preferredDate = GetString(
                    item, "preferredDeliveryDate", "PreferredDeliveryDate");

                result.Add(new SupplierRequestResponseDto
                {
                    RequestId = GetInt(
                        item, "requestId", "RequestId"),

                    ProductName = productName,

                    Quantity = Convert.ToInt32(GetDecimal(
                        item, "requestedQuantity", "RequestedQuantity")),

                    Description =
                        $"Location: {location}. Preferred date: {preferredDate}",

                    FarmerName = GetString(
                        item, "requesterName", "RequesterName"),

                    RequestedAt = GetDate(
                        item, "requestDate", "RequestDate"),

                    Status = status
                });
            }

            return result
                .OrderByDescending(r => r.RequestedAt)
                .ToList();
        }

        private static int GetInt(
            JsonElement element,
            params string[] names)
        {
            foreach (var name in names)
            {
                if (element.TryGetProperty(name, out var value) &&
                    value.ValueKind == JsonValueKind.Number &&
                    value.TryGetInt32(out var result))
                {
                    return result;
                }
            }

            return 0;
        }

        private static decimal GetDecimal(
            JsonElement element,
            params string[] names)
        {
            foreach (var name in names)
            {
                if (element.TryGetProperty(name, out var value) &&
                    value.ValueKind == JsonValueKind.Number &&
                    value.TryGetDecimal(out var result))
                {
                    return result;
                }
            }

            return 0;
        }

        private static string GetString(
            JsonElement element,
            params string[] names)
        {
            foreach (var name in names)
            {
                if (element.TryGetProperty(name, out var value) &&
                    value.ValueKind == JsonValueKind.String)
                {
                    return value.GetString() ?? "";
                }
            }

            return "";
        }

        private static DateTime GetDate(
            JsonElement element,
            params string[] names)
        {
            foreach (var name in names)
            {
                if (element.TryGetProperty(name, out var value) &&
                    value.ValueKind == JsonValueKind.String &&
                    value.TryGetDateTime(out var result))
                {
                    return result;
                }
            }

            return DateTime.MinValue;
        }
    }
}