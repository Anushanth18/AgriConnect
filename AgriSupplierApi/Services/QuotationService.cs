using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs.Quotation;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriSupplierApi.Services
{
    public class QuotationService : IQuotationService
    {
        private readonly AppDbContext _context;

        public QuotationService(AppDbContext context)
        {
            _context = context;
        }

        // CREATE QUOTATION

        public async Task<QuotationResponseDto> CreateQuotation(
            QuotationCreateDto dto, string userId)
        {
            ValidateQuotation(dto);

            var quotation = new Quotation
            {
                RequestId = dto.RequestId,
                UserId = userId,
                ProductName = dto.ProductName,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalPrice = dto.Quantity * dto.UnitPrice,
                Message = dto.Message,
                Status = "Pending",
                AvailableStock = dto.AvailableStock,
                EstimatedDeliveryDate = dto.EstimatedDeliveryDate
            };

            _context.Quotations.Add(quotation);

            await _context.SaveChangesAsync();

            return MapToDto(quotation);
        }

        // GET LOGGED-IN SUPPLIER QUOTATIONS

        public async Task<List<QuotationResponseDto>> GetMyQuotations(
            string userId)
        {
            var quotations = await _context.Quotations
                .Where(q => q.UserId == userId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return quotations.Select(MapToDto).ToList();
        }

        // GET QUOTATIONS BY FARMER REQUEST

        public async Task<List<QuotationResponseDto>>
            GetQuotationsByRequest(int requestId)
        {
            var quotations = await _context.Quotations
                .Where(q => q.RequestId == requestId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return quotations.Select(MapToDto).ToList();
        }

        // GET SINGLE QUOTATION

        public async Task<QuotationResponseDto?> GetQuotationById(
            int id, string userId)
        {
            var quotation = await _context.Quotations
                .FirstOrDefaultAsync(q =>
                    q.QuotationId == id &&
                    q.UserId == userId);

            if (quotation == null)
                return null;

            return MapToDto(quotation);
        }

        // EDIT QUOTATION

        public async Task<QuotationResponseDto?> EditQuotation(
            int id, QuotationCreateDto dto, string userId)
        {
            ValidateQuotation(dto);

            var quotation = await _context.Quotations
                .FirstOrDefaultAsync(q =>
                    q.QuotationId == id &&
                    q.UserId == userId);

            if (quotation == null)
                return null;

            if (quotation.Status != "Pending")
            {
                throw new InvalidOperationException(
                    "Only pending quotations can be edited.");
            }

            if (quotation.RequestId != dto.RequestId)
            {
                throw new ArgumentException(
                    "Request ID cannot be changed.");
            }

            var updated = await _context.Quotations
                .Where(q =>
                    q.QuotationId == id &&
                    q.UserId == userId &&
                    q.Status == "Pending")
                .ExecuteUpdateAsync(set => set

                    .SetProperty(
                        q => q.ProductName,
                        dto.ProductName)

                    .SetProperty(
                        q => q.Quantity,
                        dto.Quantity)

                    .SetProperty(
                        q => q.UnitPrice,
                        dto.UnitPrice)

                    .SetProperty(
                        q => q.TotalPrice,
                        dto.Quantity * dto.UnitPrice)

                    .SetProperty(
                        q => q.Message,
                        dto.Message)

                    .SetProperty(
                        q => q.AvailableStock,
                        dto.AvailableStock)

                    .SetProperty(
                        q => q.EstimatedDeliveryDate,
                        dto.EstimatedDeliveryDate));

            if (updated == 0)
            {
                throw new InvalidOperationException(
                    "Quotation status changed during editing.");
            }

            await _context.Entry(quotation).ReloadAsync();

            return MapToDto(quotation);
        }

        // DELETE QUOTATION

        public async Task<bool> DeleteQuotation(
            int id, string userId)
        {
            var quotation = await _context.Quotations
                .AsNoTracking()
                .FirstOrDefaultAsync(q =>
                    q.QuotationId == id &&
                    q.UserId == userId);

            if (quotation == null)
                return false;

            if (quotation.Status != "Pending")
            {
                throw new InvalidOperationException(
                    "Only pending quotations can be deleted.");
            }

            var deleted = await _context.Quotations
                .Where(q =>
                    q.QuotationId == id &&
                    q.UserId == userId &&
                    q.Status == "Pending")
                .ExecuteDeleteAsync();

            if (deleted == 0)
            {
                throw new InvalidOperationException(
                    "Quotation status changed during deletion.");
            }

            return true;
        }

        // UPDATE QUOTATION APPROVAL STATUS

        public async Task<QuotationResponseDto?> UpdateQuotationStatus(
            int id, string status)
        {
            var quotation = await _context.Quotations
                .FindAsync(id);

            if (quotation == null)
                return null;

            var allowedStatuses = new[]
            {
                "Pending",
                "Approved",
                "Rejected",
                "UnderReview",
                "Accepted"
            };

            var validStatus = allowedStatuses
                .FirstOrDefault(s =>
                    string.Equals(
                        s,
                        status,
                        StringComparison.OrdinalIgnoreCase));

            if (validStatus == null)
            {
                throw new ArgumentException(
                    "Invalid quotation status.");
            }

            if (quotation.Status == "Accepted")
            {
                throw new InvalidOperationException(
                    "Accepted quotations cannot be changed.");
            }

            if (validStatus == "Accepted" &&
                quotation.Status != "Approved")
            {
                throw new InvalidOperationException(
                    "Only approved quotations can be accepted.");
            }

            quotation.Status = validStatus;

            await _context.SaveChangesAsync();

            return MapToDto(quotation);
        }

        // VALIDATE QUOTATION

        private static void ValidateQuotation(
            QuotationCreateDto dto)
        {
            if (dto.RequestId <= 0)
            {
                throw new ArgumentException(
                    "A valid farmer request ID is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.ProductName))
            {
                throw new ArgumentException(
                    "Product name is required.");
            }

            if (dto.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero.");
            }

            if (dto.UnitPrice <= 0)
            {
                throw new ArgumentException(
                    "Unit price must be greater than zero.");
            }

            if (dto.AvailableStock < dto.Quantity)
            {
                throw new ArgumentException(
                    "Available stock is insufficient.");
            }
        }

        // CONVERT ENTITY TO RESPONSE DTO

        private QuotationResponseDto MapToDto(Quotation q)
        {
            return new QuotationResponseDto
            {
                QuotationId = q.QuotationId,
                RequestId = q.RequestId,
                ProductName = q.ProductName,
                Quantity = q.Quantity,
                UnitPrice = q.UnitPrice,
                TotalPrice = q.TotalPrice,
                Message = q.Message,
                Status = q.Status,
                CreatedAt = q.CreatedAt,
                AvailableStock = q.AvailableStock,
                EstimatedDeliveryDate = q.EstimatedDeliveryDate,

                SupplierId = _context.Suppliers
                    .Where(s => s.UserId == q.UserId)
                    .Select(s => s.SupplierId)
                    .FirstOrDefault(),

                SupplierUserId = q.UserId
            };
        }
    }
}