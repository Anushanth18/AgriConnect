using System.Net.Http.Json;
using System.Data;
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

        private static readonly string[] AllowedStatuses =
        {
            "Pending",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancelled"
        };

        public DeliveryService(
            AppDbContext context,
            HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        // Retrieve confirmed orders belonging to the supplier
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
                .Where(order =>
                    string.Equals(
                        order.Status,
                        "Confirmed",
                        StringComparison.OrdinalIgnoreCase)
                    && order.SelectedSupplierId == supplier.SupplierId
                    && order.SelectedQuotationId.HasValue)
                .ToList();

            if (confirmedOrders.Count == 0)
            {
                return confirmedOrders;
            }

            var quotationRecords = await _context.Quotations
                .AsNoTracking()
                .Where(q => q.UserId == userId)
                .Select(q => new
                {
                    q.QuotationId,
                    q.RequestId
                })
                .ToListAsync();

            var quotationKeys = quotationRecords
                .Select(q => (q.QuotationId, q.RequestId))
                .ToHashSet();

            return confirmedOrders
                .Where(order => quotationKeys.Contains(
                    (order.SelectedQuotationId!.Value,
                     order.RequestId)))
                .ToList();
        }

        // Retrieve all deliveries assigned to the supplier
        public async Task<List<DeliveryResponseDto>>
            GetMyDeliveries(string userId)
        {
            var orders = await GetConfirmedOrders(userId);

            if (orders.Count == 0)
            {
                return new List<DeliveryResponseDto>();
            }

            var orderIds = orders
                .Select(order => order.RequestId)
                .Distinct()
                .ToList();

            var deliveryRecords = await _context.Deliveries
                .AsNoTracking()
                .Where(delivery =>
                    orderIds.Contains(delivery.OrderId))
                .OrderByDescending(delivery =>
                    delivery.UpdatedAt)
                .ToListAsync();

            var deliveryLookup = deliveryRecords
                .GroupBy(delivery => delivery.OrderId)
                .ToDictionary(
                    group => group.Key,
                    group => group.First());

            return orders
                .Select(order =>
                {
                    deliveryLookup.TryGetValue(
                        order.RequestId,
                        out var delivery);

                    return MapToDto(order, delivery);
                })
                .OrderByDescending(delivery =>
                    delivery.UpdatedAt)
                .ToList();
        }

        // Retrieve a specific delivery
        public async Task<DeliveryResponseDto?>
            GetDeliveryById(int id, string userId)
        {
            var orders = await GetConfirmedOrders(userId);

            var order = orders.FirstOrDefault(
                item => item.RequestId == id);

            if (order == null)
            {
                return null;
            }

            var delivery = await _context.Deliveries
                .AsNoTracking()
                .Where(item => item.OrderId == id)
                .OrderByDescending(item => item.UpdatedAt)
                .FirstOrDefaultAsync();

            return MapToDto(order, delivery);
        }

        // Update the delivery progress
        public async Task<DeliveryResponseDto?>
            UpdateDeliveryStatus(
                int id,
                string status,
                string userId)
        {
            var validStatus = AllowedStatuses
                .FirstOrDefault(item =>
                    string.Equals(
                        item,
                        status,
                        StringComparison.OrdinalIgnoreCase));

            if (validStatus == null)
            {
                throw new ArgumentException(
                    "Invalid delivery status.");
            }

            var orders = await GetConfirmedOrders(userId);

            var order = orders.FirstOrDefault(
                item => item.RequestId == id);

            if (order == null)
            {
                return null;
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var delivery = await _context.Deliveries
                .Where(item => item.OrderId == id)
                .OrderByDescending(item => item.UpdatedAt)
                .FirstOrDefaultAsync();

            string currentStatus =
                delivery?.Status ?? "Pending";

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
                    OrderId = order.RequestId
                };

                _context.Deliveries.Add(delivery);
            }

            delivery.Status = validStatus;
            delivery.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return MapToDto(order, delivery);
        }

        // Validate permitted delivery status changes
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

            switch (current.ToLowerInvariant())
            {
                case "pending":
                    return next == "Processing"
                        || next == "Cancelled";

                case "processing":
                    return next == "Shipped"
                        || next == "Cancelled";

                case "shipped":
                    return next == "Delivered";

                default:
                    return false;
            }
        }

        // Convert order and delivery data into a response DTO
        private static DeliveryResponseDto MapToDto(
            FarmerOrderDto order,
            DeliveryRecord? delivery)
        {
            return new DeliveryResponseDto
            {
                DeliveryId = order.RequestId,
                OrderId = order.RequestId,
                FarmerId = order.FarmerId,
                SupplierId = order.SelectedSupplierId ?? 0,
                QuotationId = order.SelectedQuotationId ?? 0,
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

        // Data received from the Farmer API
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