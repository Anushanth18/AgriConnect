using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;
using Microsoft.EntityFrameworkCore;


namespace FarmerApi.Services
{
    public class FarmerService : IFarmerService
    {
        private readonly FarmerDbContext _context;

        public FarmerService(FarmerDbContext context)
        {
            _context = context;
        }

        // Farmer Registration
        public async Task<FarmerResponseDto> RegisterFarmer(
            FarmerRegisterDto farmer)
        {
            var newFarmer = new Farmer
            {
                FullName = farmer.FullName,
                Email = farmer.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(farmer.Password),
                PhoneNumber = farmer.PhoneNumber
            };

            _context.Farmers.Add(newFarmer);
            await _context.SaveChangesAsync();

            return new FarmerResponseDto
            {
                FarmerId = newFarmer.FarmerId,
                FullName = newFarmer.FullName,
                Email = newFarmer.Email,
                PhoneNumber = newFarmer.PhoneNumber
            };
        }

        // Get All Farmer Details
        public async Task<List<FarmerResponseDto>> GetAllFarmers()
        {
            return await _context.Farmers
                .Select(f => new FarmerResponseDto
                {
                    FarmerId = f.FarmerId,
                    FullName = f.FullName,
                    Email = f.Email,
                    PhoneNumber = f.PhoneNumber
                })
                .ToListAsync();
        }

        // Get Farmer Details by ID
        public async Task<FarmerResponseDto?> GetFarmerById(int id)
        {
            var farmer = await _context.Farmers
                .FirstOrDefaultAsync(f => f.FarmerId == id);

            if (farmer == null)
            {
                return null;
            }

            return new FarmerResponseDto
            {
                FarmerId = farmer.FarmerId,
                FullName = farmer.FullName,
                Email = farmer.Email,
                PhoneNumber = farmer.PhoneNumber
            };
        }
    }
}