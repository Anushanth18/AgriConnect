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

        public async Task<QuotationResponseDto> CreateQuotation(
            QuotationCreateDto dto, string userId)
        {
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

        public async Task<List<QuotationResponseDto>> GetMyQuotations(
            string userId)
        {
            return await _context.Quotations
                .Where(q => q.UserId == userId)
                .Select(q => new QuotationResponseDto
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
                    SupplierId = _context.Suppliers.Where(s => s.UserId == q.UserId).Select(s => s.SupplierId).FirstOrDefault(),
                    SupplierUserId = q.UserId
                })
                .ToListAsync();
        }

        public async Task<List<QuotationResponseDto>> GetQuotationsByRequest(int requestId)
        {
            return await _context.Quotations
                .Where(q => q.RequestId == requestId)
                .Select(q => new QuotationResponseDto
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
                    SupplierId = _context.Suppliers.Where(s => s.UserId == q.UserId).Select(s => s.SupplierId).FirstOrDefault(),
                    SupplierUserId = q.UserId
                })
                .ToListAsync();
        }

        public async Task<QuotationResponseDto?> GetQuotationById(
            int id, string userId)
        {
            var quotation = await _context.Quotations
                .FirstOrDefaultAsync(q =>
                    q.QuotationId == id && q.UserId == userId);

            return quotation == null ? null : MapToDto(quotation);
        }

        public async Task<QuotationResponseDto?> UpdateQuotationStatus(int id, string status)
        {
            var quotation = await _context.Quotations.FindAsync(id);
            if (quotation == null)
                return null;
            if (!new[] { "Pending", "Approved", "Rejected", "UnderReview" }.Contains(status))
                throw new ArgumentException("Invalid quotation status.");

            quotation.Status = status;
            await _context.SaveChangesAsync();
            return MapToDto(quotation);
        }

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
                SupplierId = _context.Suppliers.Where(s => s.UserId == q.UserId).Select(s => s.SupplierId).FirstOrDefault(),
                SupplierUserId = q.UserId
            };
        }
    }
}