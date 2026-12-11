using System.Net.Http.Json;
using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs.Delivery;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriSupplierApi.Services
{
    public class DeliveryService : IDeliveryService
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;

        public DeliveryService(
            AppDbContext context,
            HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        // GET CONFIRMED FARMER ORDERS

        private async Task<List<FarmerOrderDto>>
            GetConfirmedOrders(string userId)
        {
            var supplier = await _context.Suppliers
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (supplier == null)
            {
                throw new UnauthorizedAccessException(
                    "Supplier account not found.");
            }

            var requests = await _httpClient
                .GetFromJsonAsync<List<FarmerOrderDto>>(
                    "api/FarmerRequest");

            if (requests == null)
            {
                throw new InvalidOperationException(
                    "Farmer API returned no request data.");
            }

            var confirmedOrders = requests
                .Where(r =>
                    string.Equals(
                        r.Status,
                        "Confirmed",
                        StringComparison.OrdinalIgnoreCase)
                    && r.SelectedSupplierId == supplier.SupplierId
                    && r.SelectedQuotationId.HasValue)
                .ToList();

            var quotations = await _context.Quotations
                .AsNoTracking()
                .Where(q => q.UserId == userId)
                .ToListAsync();

            return confirmedOrders
                .Where(r => quotations.Any(q =>
                    q.QuotationId == r.SelectedQuotationId
                    && q.RequestId == r.RequestId))
                .ToList();
        }

        // GET MY DELIVERIES

        public async Task<List<DeliveryResponseDto>>
            GetMyDeliveries(string userId)
        {
            var orders = await GetConfirmedOrders(userId);

            var orderIds = orders
                .Select(o => o.RequestId)
                .ToList();

            var deliveries = await _context.Deliveries
                .AsNoTracking()
                .Where(d => orderIds.Contains(d.OrderId))
                .ToListAsync();

            var result = new List<DeliveryResponseDto>();

            foreach (var order in orders)
            {
                var delivery = deliveries
                    .Where(d => d.OrderId == order.RequestId)
                    .OrderByDescending(d => d.UpdatedAt)
                    .FirstOrDefault();

                result.Add(MapToDto(order, delivery));
            }

            return result
                .OrderByDescending(d => d.UpdatedAt)
                .ToList();
        }

        // GET SINGLE DELIVERY

        public async Task<DeliveryResponseDto?>
            GetDeliveryById(int id, string userId)
        {
            var deliveries = await GetMyDeliveries(userId);

            return deliveries.FirstOrDefault(
                d => d.DeliveryId == id);
        }

        // UPDATE DELIVERY STATUS

        public async Task<DeliveryResponseDto?>
            UpdateDeliveryStatus(
                int id,
                string status,
                string userId)
        {
            var allowedStatuses = new[]
            {
                "Pending",
                "Processing",
                "Shipped",
                "Delivered",
                "Cancelled"
            };

            var validStatus = allowedStatuses
                .FirstOrDefault(s => string.Equals(
                    s,
                    status,
                    StringComparison.OrdinalIgnoreCase));

            if (validStatus == null)
            {
                throw new ArgumentException(
                    "Invalid delivery status.");
            }

            // The API uses the farmer request ID as
            // the public delivery identifier.

            var orders = await GetConfirmedOrders(userId);

            var order = orders.FirstOrDefault(
                o => o.RequestId == id);

            if (order == null)
                return null;

            // Prevent duplicate delivery records during
            // simultaneous update requests.

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            var delivery = await _context.Deliveries
                .Where(d => d.OrderId == order.RequestId)
                .OrderByDescending(d => d.UpdatedAt)
                .FirstOrDefaultAsync();

            var currentStatus = delivery?.Status ?? "Pending";

            if (!IsValidTransition(currentStatus, validStatus))
            {
                throw new InvalidOperationException(
                    $"Cannot change delivery status from " +
                    $"{currentStatus} to {validStatus}.");
            }

            if (delivery == null)
            {
                delivery = new DeliveryRecord
                {
                    OrderId = order.RequestId,
                    Status = validStatus,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Deliveries.Add(delivery);
            }
            else
            {
                delivery.Status = validStatus;
                delivery.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return MapToDto(order, delivery);
        }

        // VALIDATE DELIVERY STATUS TRANSITION

        private static bool IsValidTransition(
            string current,
            string next)
        {
            if (string.Equals(
                current,
                next,
                StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return current.ToLowerInvariant() switch
            {
                "pending" =>
                    next == "Processing" ||
                    next == "Cancelled",

                "processing" =>
                    next == "Shipped" ||
                    next == "Cancelled",

                "shipped" =>
                    next == "Delivered",

                _ => false
            };
        }

        // MAP FARMER ORDER TO DELIVERY RESPONSE

        private static DeliveryResponseDto MapToDto(
            FarmerOrderDto order,
            DeliveryRecord? delivery)
        {
            return new DeliveryResponseDto
            {
                DeliveryId = order.RequestId,

                OrderId = order.RequestId,

                FarmerId = order.FarmerId,

                SupplierId =
                    order.SelectedSupplierId ?? 0,

                QuotationId =
                    order.SelectedQuotationId ?? 0,

                ProductName = order.ItemName,

                Quantity = order.RequestedQuantity,

                FarmerName = order.RequesterName,

                DeliveryLocation = order.DeliveryLocation,

                PreferredDeliveryDate =
                    order.PreferredDeliveryDate,

                Status = delivery?.Status ?? "Pending",

                UpdatedAt =
                    delivery?.UpdatedAt ?? order.RequestDate
            };
        }

        // FARMER API RESPONSE MODEL

        public class FarmerOrderDto
        {
            public int RequestId { get; set; }

            public int FarmerId { get; set; }

            public string RequesterName { get; set; } = "";

            public string ItemName { get; set; } = "";

            public decimal RequestedQuantity { get; set; }

            public string DeliveryLocation { get; set; } = "";

            public DateTime RequestDate { get; set; }

            public DateTime? PreferredDeliveryDate { get; set; }

            public string Status { get; set; } = "";

            public int? SelectedSupplierId { get; set; }

            public int? SelectedQuotationId { get; set; }
        }
    }
}