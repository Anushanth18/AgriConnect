using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs.Supplier;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriSupplierApi.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly AppDbContext _context;

        public SupplierService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SupplierResponseDto> CreateSupplier(
            SupplierCreateDto dto, string userId)
        {
            var existingSupplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (existingSupplier != null)
                throw new InvalidOperationException(
                    "Supplier profile already exists.");

            var supplier = new Supplier
            {
                UserId = userId,
                BusinessName = dto.BusinessName,
                ContactNumber = dto.ContactNumber,
                Email = dto.Email,
                Address = dto.Address,
                Description = dto.Description
            };

            _context.Suppliers.Add(supplier);

            await _context.SaveChangesAsync();

            return MapToDto(supplier);
        }

        public async Task<SupplierResponseDto?> GetSupplierById(int id)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == id);

            return supplier == null ? null : MapToDto(supplier);
        }

        public async Task<SupplierResponseDto?> GetSupplierByUserId(
            string userId)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.UserId == userId);

            return supplier == null ? null : MapToDto(supplier);
        }

        public async Task<SupplierResponseDto?> UpdateSupplier(
            int id, SupplierUpdateDto dto, string userId)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s =>
                    s.SupplierId == id && s.UserId == userId);

            if (supplier == null)
                return null;

            supplier.BusinessName = dto.BusinessName;
            supplier.ContactNumber = dto.ContactNumber;
            supplier.Email = dto.Email;
            supplier.Address = dto.Address;
            supplier.Description = dto.Description;

            await _context.SaveChangesAsync();

            return MapToDto(supplier);
        }

        public async Task<bool> DeleteSupplier(int id, string userId)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s =>
                    s.SupplierId == id && s.UserId == userId);

            if (supplier == null)
                return false;

            _context.Suppliers.Remove(supplier);

            await _context.SaveChangesAsync();

            return true;
        }

        private static SupplierResponseDto MapToDto(Supplier supplier)
        {
            return new SupplierResponseDto
            {
                SupplierId = supplier.SupplierId,
                BusinessName = supplier.BusinessName,
                ContactNumber = supplier.ContactNumber,
                Email = supplier.Email,
                Address = supplier.Address,
                Description = supplier.Description
            };
        }
    }
}