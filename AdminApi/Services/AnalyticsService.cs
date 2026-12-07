using AdminApi.Data;
using AdminApi.DTOs;
using AdminApi.IServices;

namespace AdminApi.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly AdminDbContext _context;

        public AnalyticsService(AdminDbContext context)
        {
            _context = context;
        }

        public AnalyticsDto GetAnalytics()
        {
            return new AnalyticsDto
            {
                TotalFarmers = 0,
                TotalSuppliers = 0,
                TotalOfficers = 0,
                TotalUserAccounts = _context.UserAccounts.Count(),
                ActiveUsers = _context.UserAccounts.Count(u => u.Status == "Active"),
                InactiveUsers = _context.UserAccounts.Count(u => u.Status == "Inactive"),
                RecentUsers = _context.UserAccounts
                    .OrderByDescending(u => u.UserAccountId)
                    .Take(5)
                    .ToList()
            };
        }
    }
}