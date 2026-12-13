using AdminApi.Data;
using AdminApi.DTOs;
using AdminApi.IServices;
using Microsoft.EntityFrameworkCore;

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
            var totals = new { Farmers = 0, Suppliers = 0, Officers = 0, Transactions = 0 };
            try
            {
                _context.Database.OpenConnection();
                using var command = _context.Database.GetDbConnection().CreateCommand();
                command.CommandText = @"
SELECT
 (SELECT COUNT(*) FROM AgriFarmerDB.dbo.Farmers),
 (SELECT COUNT(*) FROM AgriSupplierDB.dbo.Suppliers),
 (SELECT COUNT(*) FROM AgriOfficerDB.dbo.OfficerAccounts),
 (SELECT COUNT(*) FROM AgriSupplierDB.dbo.Quotations);";
                using var reader = command.ExecuteReader();
                if (reader.Read())
                    totals = new { Farmers = reader.GetInt32(0), Suppliers = reader.GetInt32(1), Officers = reader.GetInt32(2), Transactions = reader.GetInt32(3) };
            }
            catch
            {
                // Keep the API available if an external database is temporarily unreachable.
            }
            finally
            {
                _context.Database.CloseConnection();
            }

            return new AnalyticsDto
            {
                TotalFarmers = totals.Farmers,
                TotalSuppliers = totals.Suppliers,
                TotalOfficers = totals.Officers,
                TotalTransactions = totals.Transactions,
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