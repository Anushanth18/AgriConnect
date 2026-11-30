using FarmerApi.Entities;

namespace FarmerApi.IServices
{
    public interface IFarmerService
    {
        Task<List<Farmer>> GetAllFarmers();

        Task<Farmer> AddFarmer(Farmer farmer);
    }
} 
