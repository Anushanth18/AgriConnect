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
                Status = "Pending"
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
                    CreatedAt = q.CreatedAt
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

        private static QuotationResponseDto MapToDto(Quotation q)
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
                CreatedAt = q.CreatedAt
            };
        }
    }
}