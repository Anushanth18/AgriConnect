using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs.Dashboard;
using AgriSupplierApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriSupplierApi.Services
{
    public class SupplierDashboardService : ISupplierDashboardService
    {
        private readonly AppDbContext _context;

        public SupplierDashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SupplierDashboardDto> GetDashboard(
            string userId)
        {
            // Retrieve inventory statistics
            var inventorySummary = await _context.Inventories
                .AsNoTracking()
                .Where(item => item.UserId == userId)
                .GroupBy(item => item.UserId)
                .Select(group => new
                {
                    ProductCount = group.Count(),

                    StockQuantity = group.Sum(
                        item => (int?)item.Quantity) ?? 0
                })
                .FirstOrDefaultAsync();

            // Retrieve quotation statistics
            var quotationSummary = await _context.Quotations
                .AsNoTracking()
                .Where(item => item.UserId == userId)
                .GroupBy(item => item.UserId)
                .Select(group => new
                {
                    QuotationCount = group.Count(),

                    PendingCount = group.Count(
                        item => item.Status == "Pending"),

                    AcceptedCount = group.Count(
                        item => item.Status == "Accepted")
                })
                .FirstOrDefaultAsync();

            // Prepare supplier dashboard response
            return new SupplierDashboardDto
            {
                TotalProducts =
                    inventorySummary?.ProductCount ?? 0,

                TotalStock =
                    inventorySummary?.StockQuantity ?? 0,

                TotalQuotations =
                    quotationSummary?.QuotationCount ?? 0,

                PendingQuotations =
                    quotationSummary?.PendingCount ?? 0,

                AcceptedQuotations =
                    quotationSummary?.AcceptedCount ?? 0
            };
        }
    }
}