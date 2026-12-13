using AgriSupplierApi.DTOs.Dashboard;

namespace AgriSupplierApi.IServices
{
    public interface ISupplierDashboardService
    {
        /// <summary>
        /// Retrieves inventory and quotation statistics
        /// for the authenticated supplier.
        /// </summary>
        /// <param name="userId">Supplier account identifier.</param>
        /// <returns>Supplier dashboard statistics.</returns>
        Task<SupplierDashboardDto> GetDashboard(string userId);
    }
}