using FarmerApi.Entities;
using FarmerApi.IServices;
using Microsoft.EntityFrameworkCore;
using FarmerApi.Data;

namespace FarmerApi.Services
{
    public class FarmerService : IFarmerService
    {
        private readonly FarmerDbContext _context;

        public FarmerService(FarmerDbContext context)
        {
            _context = context;
        }

        public async Task<List<Farmer>> GetAllFarmers()
        {
            return await _context.Farmers.ToListAsync();
        }

        public async Task<Farmer> AddFarmer(Farmer farmer)
        {
            _context.Farmers.Add(farmer);

            await _context.SaveChangesAsync();

            return farmer;
        }
    }
}