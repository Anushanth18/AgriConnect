using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace FarmerApi.Services
{
    public class CropService : ICropService
    {
        private readonly FarmerDbContext _context;

        public CropService(FarmerDbContext context)
        {
            _context = context;
        }

        public async Task<CropResponseDto> CreateCrop(CropCreateDto crop)
        {
            var newCrop = new Crop
            {
                CropName = crop.CropName,
                Description = crop.Description,
                Quantity = crop.Quantity,
                Price = crop.Price,
                FarmerId = crop.FarmerId
            };

            _context.Crops.Add(newCrop);
            await _context.SaveChangesAsync();

            return new CropResponseDto
            {
                CropId = newCrop.CropId,
                CropName = newCrop.CropName,
                Description = newCrop.Description,
                Quantity = newCrop.Quantity,
                Price = newCrop.Price,
                FarmerId = newCrop.FarmerId
            };
        }

        public async Task<List<CropResponseDto>> GetAllCrops()
        {
            return await _context.Crops
                .Select(c => new CropResponseDto
                {
                    CropId = c.CropId,
                    CropName = c.CropName,
                    Description = c.Description,
                    Quantity = c.Quantity,
                    Price = c.Price,
                    FarmerId = c.FarmerId
                })
                .ToListAsync();
        }

        public async Task<CropResponseDto?> GetCropById(int id)
        {
            var crop = await _context.Crops
                .FirstOrDefaultAsync(c => c.CropId == id);

            if (crop == null) return null;

            return new CropResponseDto
            {
                CropId = crop.CropId,
                CropName = crop.CropName,
                Description = crop.Description,
                Quantity = crop.Quantity,
                Price = crop.Price,
                FarmerId = crop.FarmerId
            };
        }

        public async Task<CropResponseDto?> UpdateCrop(int id, CropUpdateDto updateDto)
        {
            var crop = await _context.Crops
                .FirstOrDefaultAsync(c => c.CropId == id);

            if (crop == null)
                return null;

            crop.Quantity = updateDto.Quantity;
            crop.Price = updateDto.Price;

            await _context.SaveChangesAsync();

            return new CropResponseDto
            {
                CropId = crop.CropId,
                CropName = crop.CropName,
                Description = crop.Description,
                Quantity = crop.Quantity,
                Price = crop.Price,
                FarmerId = crop.FarmerId
            };
        }

        public async Task<bool> DeleteCrop(int id)
        {
            var crop = await _context.Crops.FindAsync(id);

            if (crop == null)
                return false;

            _context.Crops.Remove(crop);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}