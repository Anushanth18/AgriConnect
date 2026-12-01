using AgriSupplierApi.DTOs.Inventory;

namespace AgriSupplierApi.IServices
{
    public interface IInventoryService
    {
        Task<InventoryResponseDto> AddInventory(
            InventoryCreateDto dto, string userId);

        Task<List<InventoryResponseDto>> GetAllInventory(
            string userId);

        Task<InventoryResponseDto?> GetInventoryById(
            int id, string userId);

        Task<InventoryResponseDto?> UpdateInventory(
            int id, InventoryUpdateDto dto, string userId);

        Task<bool> DeleteInventory(
            int id, string userId);
    }
}