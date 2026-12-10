using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs.Delivery;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriSupplierApi.Services
{
    public class DeliveryService : IDeliveryService
    {
        private readonly AppDbContext _context;

        public DeliveryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UpdateDeliveryStatus(int deliveryId, DeliveryStatusUpdateDto dto)
        {
            var delivery = await _context.Deliveries.FindAsync(deliveryId);
            if (delivery == null)
            {
                delivery = new DeliveryRecord
                {
                    OrderId = deliveryId,
                    Status = dto.Status,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Deliveries.Add(delivery);
            }
            else
            {
                delivery.Status = dto.Status;
                delivery.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<DeliveryRecord>> GetDeliveries()
        {
            return await _context.Deliveries
                .OrderByDescending(d => d.UpdatedAt)
                .ToListAsync();
        }
    }
}