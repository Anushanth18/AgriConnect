using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace FarmerApi.Services
{
    public class FarmerRequestService : IFarmerRequestService
    {
        private readonly FarmerDbContext _context;

        public FarmerRequestService(FarmerDbContext context)
        {
            _context = context;
        }

        public async Task<FarmerRequestResponseDto> CreateRequest(FarmerRequestCreateDto request)
        {
            var farmerRequest = new FarmerRequest
            {
                FarmerId = request.FarmerId,
                CropId = request.CropId,
                RequesterName = request.RequesterName,
                RequesterContact = request.RequesterContact,
                RequestedQuantity = request.RequestedQuantity,
                RequestDate = DateTime.UtcNow,
                Status = "Pending"
            };

            _context.FarmerRequests.Add(farmerRequest);
            await _context.SaveChangesAsync();

            return MapToDto(farmerRequest);
        }

        public async Task<List<FarmerRequestResponseDto>> GetAllRequests()
        {
            var requests = await _context.FarmerRequests.ToListAsync();

            return requests.Select(MapToDto).ToList();
        }

        public async Task<FarmerRequestResponseDto?> GetRequestById(int id)
        {
            var request = await _context.FarmerRequests.FindAsync(id);

            if (request == null)
                return null;

            return MapToDto(request);
        }
        public async Task<FarmerRequestResponseDto?> ConfirmRequest(int id)
        {
            var request = await _context.FarmerRequests.FindAsync(id);

            if (request == null)
            return null;

            request.Status = "Confirmed";

            await _context.SaveChangesAsync();

             return MapToDto(request);
        }

        private static FarmerRequestResponseDto MapToDto(FarmerRequest request)
        {
            return new FarmerRequestResponseDto
            {
                RequestId = request.RequestId,
                FarmerId = request.FarmerId,
                CropId = request.CropId,
                RequesterName = request.RequesterName,
                RequesterContact = request.RequesterContact,
                RequestedQuantity = request.RequestedQuantity,
                RequestDate = request.RequestDate,
                Status = request.Status
            };
        }
    }
}