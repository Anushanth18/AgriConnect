using AgriSupplierApi.DTOs.Quotation;

namespace AgriSupplierApi.IServices
{
    public interface IQuotationService
    {
        // Create a quotation for a farmer request
        Task<QuotationResponseDto> CreateQuotation(
            QuotationCreateDto dto,
            string userId);

        // Get quotations created by the logged-in supplier
        Task<List<QuotationResponseDto>> GetMyQuotations(
            string userId);

        // Get a specific supplier quotation
        Task<QuotationResponseDto?> GetQuotationById(
            int id,
            string userId);

        // Get quotations for a specific farmer request
        Task<List<QuotationResponseDto>> GetQuotationsByRequest(
            int requestId);

        // Edit an existing quotation
        Task<QuotationResponseDto?> EditQuotation(
            int id,
            QuotationCreateDto dto,
            string userId);

        // Delete an existing quotation
        Task<bool> DeleteQuotation(
            int id,
            string userId);

        // Update quotation approval status
        Task<QuotationResponseDto?> UpdateQuotationStatus(
            int id,
            string status);
    }
}