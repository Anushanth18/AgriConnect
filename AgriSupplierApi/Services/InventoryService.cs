using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs.Inventory;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriSupplierApi.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly AppDbContext _context;

        public InventoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<InventoryResponseDto> AddInventory(
            InventoryCreateDto dto, string userId)
        {
            var inventory = new Inventory
            {
                UserId = userId,
                ProductName = dto.ProductName,
                Category = dto.Category,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                Description = dto.Description
            };

            _context.Inventories.Add(inventory);

            await _context.SaveChangesAsync();

            return MapToDto(inventory);
        }

        public async Task<List<InventoryResponseDto>> GetAllInventory(
            string userId)
        {
            return await _context.Inventories
                .Where(i => i.UserId == userId)
                .Select(i => new InventoryResponseDto
                {
                    InventoryId = i.InventoryId,
                    ProductName = i.ProductName,
                    Category = i.Category,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Description = i.Description
                })
                .ToListAsync();
        }

        public async Task<InventoryResponseDto?> GetInventoryById(
            int id, string userId)
        {
            var inventory = await _context.Inventories
                .FirstOrDefaultAsync(i =>
                    i.InventoryId == id &&
                    i.UserId == userId);

            return inventory == null ? null : MapToDto(inventory);
        }

        public async Task<InventoryResponseDto?> UpdateInventory(
            int id, InventoryUpdateDto dto, string userId)
        {
            var inventory = await _context.Inventories
                .FirstOrDefaultAsync(i =>
                    i.InventoryId == id &&
                    i.UserId == userId);

            if (inventory == null)
                return null;

            inventory.ProductName = dto.ProductName;
            inventory.Category = dto.Category;
            inventory.Quantity = dto.Quantity;
            inventory.UnitPrice = dto.UnitPrice;
            inventory.Description = dto.Description;

            await _context.SaveChangesAsync();

            return MapToDto(inventory);
        }

        public async Task<bool> DeleteInventory(
            int id, string userId)
        {
            var inventory = await _context.Inventories
                .FirstOrDefaultAsync(i =>
                    i.InventoryId == id &&
                    i.UserId == userId);

            if (inventory == null)
                return false;

            _context.Inventories.Remove(inventory);

            await _context.SaveChangesAsync();

            return true;
        }

        private static InventoryResponseDto MapToDto(
            Inventory inventory)
        {
            return new InventoryResponseDto
            {
                InventoryId = inventory.InventoryId,
                ProductName = inventory.ProductName,
                Category = inventory.Category,
                Quantity = inventory.Quantity,
                UnitPrice = inventory.UnitPrice,
                Description = inventory.Description
            };
        }
    }
}