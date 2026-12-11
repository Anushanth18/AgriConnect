using System.Net.Http.Json;
using System.Text.Json;
using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace FarmerApi.Services
{
    public class FarmerRequestService : IFarmerRequestService
    {
        private readonly FarmerDbContext _context;

        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _config;
        public FarmerRequestService(FarmerDbContext context, IHttpClientFactory http, IConfiguration config)
        {
            _context = context; _http = http; _config = config;
        }

        public async Task<FarmerRequestResponseDto> CreateRequest(FarmerRequestCreateDto request)
        {
            var farmerRequest = new FarmerRequest
            {
                FarmerId = request.FarmerId,
                CropId = request.CropId,
                RequesterName = request.RequesterName,
                RequesterContact = request.RequesterContact,
                RequestedQuantity = request.RequestedQuantity,
                RequestDate = DateTime.UtcNow,
                Status = "Pending",
                ItemName = request.ItemName,
                DeliveryLocation = request.DeliveryLocation,
                PreferredDeliveryDate = request.PreferredDeliveryDate
            };

            _context.FarmerRequests.Add(farmerRequest);
            await _context.SaveChangesAsync();

            return MapToDto(farmerRequest);
        }

        public async Task<List<FarmerRequestResponseDto>> GetAllRequests()
        {
            var requests = await _context.FarmerRequests.ToListAsync();

            return requests.Select(MapToDto).ToList();
        }

        public async Task<FarmerRequestResponseDto?> GetRequestById(int id)
        {
            var request = await _context.FarmerRequests.FindAsync(id);

            if (request == null)
                return null;

            return MapToDto(request);
        }
        public async Task<FarmerRequestResponseDto?> ConfirmRequest(int id)
        {
            var request = await _context.FarmerRequests.FindAsync(id);

            if (request == null)
            return null;

            throw new ArgumentException("Select an approved supplier quotation instead.");
            /*
            await _context.SaveChangesAsync();

             return MapToDto(request); */
        }
        public async Task<FarmerRequestResponseDto?> ConfirmSupplier(int id, ConfirmSupplyRequestDto confirmation)
        {
            var request = await _context.FarmerRequests.FindAsync(id);
            if (request == null)
                return null;
            if (confirmation.SupplierId <= 0 || confirmation.QuotationId <= 0)
                throw new ArgumentException("Supplier ID and quotation ID are required.");

            if (request.Status != "Approved") throw new ArgumentException("Request must be approved first.");
            var client = _http.CreateClient();
            var url = (_config["SupplierApi:BaseUrl"] ?? "http://localhost:5093").TrimEnd('/');
            JsonElement[]? quotes;
            try { quotes = await client.GetFromJsonAsync<JsonElement[]>($"{url}/api/Quotations/request/{id}"); }
            catch (HttpRequestException) { throw new ArgumentException("Supplier API unavailable."); }
            var valid = quotes != null && quotes.Any(q => q.GetProperty("quotationId").GetInt32() == confirmation.QuotationId && q.GetProperty("supplierId").GetInt32() == confirmation.SupplierId && q.GetProperty("status").GetString() == "Approved");
            if (!valid) throw new ArgumentException("Select an approved quotation belonging to this request and supplier.");
            request.SelectedSupplierId = confirmation.SupplierId;
            request.SelectedQuotationId = confirmation.QuotationId;
            request.Status = "Confirmed";
            await _context.SaveChangesAsync();
            return MapToDto(request);
        }

        public async Task<bool> UpdateRequestStatus(int id, string status)
        {
            var validStatuses = new[] { "Pending", "Approved", "Rejected", "UnderReview" };
            if (!validStatuses.Contains(status))
                throw new ArgumentException("Invalid status. Must be Pending, Approved, Rejected, Confirmed, or UnderReview.");

            var request = await _context.FarmerRequests.FindAsync(id);
            if (request == null)
                return false;

            if (request.Status == "Confirmed") throw new ArgumentException("Confirmed orders cannot be reviewed again.");
            request.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        private static FarmerRequestResponseDto MapToDto(FarmerRequest request)
        {
            return new FarmerRequestResponseDto
            {
                RequestId = request.RequestId,
                FarmerId = request.FarmerId,
                CropId = request.CropId,
                RequesterName = request.RequesterName,
                RequesterContact = request.RequesterContact,
                RequestedQuantity = request.RequestedQuantity,
                RequestDate = request.RequestDate,
                Status = request.Status,
                ItemName = request.ItemName,
                DeliveryLocation = request.DeliveryLocation,
                PreferredDeliveryDate = request.PreferredDeliveryDate,
                SelectedSupplierId = request.SelectedSupplierId,
                SelectedQuotationId = request.SelectedQuotationId
            };
        }
    }
}