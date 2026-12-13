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
            var inventory = _context.Inventories
                .Where(i => i.UserId == userId);

            var quotations = _context.Quotations
                .Where(q => q.UserId == userId);

            return new SupplierDashboardDto
            {
                TotalProducts = await inventory.CountAsync(),

                TotalStock = await inventory
                    .SumAsync(i => (int?)i.Quantity) ?? 0,

                TotalQuotations = await quotations.CountAsync(),

                PendingQuotations = await quotations
                    .CountAsync(q => q.Status == "Pending"),

                AcceptedQuotations = await quotations
                    .CountAsync(q => q.Status == "Accepted")
            };
        }
    }
}