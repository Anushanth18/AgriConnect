using AgriSupplierApi.DTOs.Dashboard;

namespace AgriSupplierApi.IServices
{
    public interface ISupplierDashboardService
    {
        Task<SupplierDashboardDto> GetDashboard(string userId);
    }
}