using AgriSupplierApi.DTOs.Quotation;

namespace AgriSupplierApi.IServices
{
    public interface IQuotationService
    {
        Task<QuotationResponseDto> CreateQuotation(
            QuotationCreateDto dto, string userId);

        Task<List<QuotationResponseDto>> GetMyQuotations(
            string userId);

        Task<QuotationResponseDto?> GetQuotationById(
            int id, string userId);

        Task<List<QuotationResponseDto>> GetQuotationsByRequest(int requestId);
        Task<QuotationResponseDto?> UpdateQuotationStatus(int id, string status);
    }
}