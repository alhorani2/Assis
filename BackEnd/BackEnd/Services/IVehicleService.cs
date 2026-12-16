using BackEnd.Models;

namespace BackEnd.Services
{
    public interface IVehicleService
    {
        Task<List<AllMakes>> GetMakesAsync(string? search = null, int? limit = null, CancellationToken cancellationToken = default);
        Task<List<VehicleTypeDto>> GetVehicleTypesForMakeAsync(int makeId, CancellationToken cancellationToken = default);
        Task<List<VehicleModelDto>> GetModelsAsync(int makeId, int modelYear, string? vehicleType = null, CancellationToken cancellationToken = default);
    }
}
