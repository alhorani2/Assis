using System.Net.Http.Json;

using BackEnd.Models;

using Microsoft.Extensions.Caching.Memory;

namespace BackEnd.Services
{
    public class VehiclesService(HttpClient _httpClient,
            ILogger<VehiclesService> _logger) : IVehicleService
    {
        private static readonly TimeSpan LookupCacheDuration = TimeSpan.FromMinutes(30);      

        public async Task<List<AllMakes>> GetMakesAsync(
            string? search = null,
            int? limit = null,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Fetching all makes from NHTSA vPIC API");

            var response = await _httpClient.GetFromJsonAsync<NhtsaApiResponse<NhtsaMakeItem>>(
                "getallmakes?format=json",
                cancellationToken);

            var rawMakes = response?.Results ?? new List<NhtsaMakeItem>();

            IEnumerable<AllMakes> makes = rawMakes
                .Where(m => m.MakeId > 0 && !string.IsNullOrWhiteSpace(m.MakeName))
                .Select(m => new AllMakes(m.MakeId, m.MakeName.Trim()))
                .OrderBy(m => m.MakeName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                // Put names that start with the search term first, then other matches
                makes = makes
                    .Where(m => m.MakeName.Contains(term, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(m => m.MakeName.StartsWith(term, StringComparison.OrdinalIgnoreCase))
                    .ThenBy(m => m.MakeName, StringComparer.OrdinalIgnoreCase);
            }

            if (limit.HasValue && limit.Value > 0)
            {
                makes = makes.Take(limit.Value);
            }

            return makes.ToList();
        }

        public async Task<List<VehicleTypeDto>> GetVehicleTypesForMakeAsync(
            int makeId,
            CancellationToken cancellationToken = default)
        {
            if (makeId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(makeId), "Make ID must be a positive integer.");
            }

            _logger.LogInformation("Fetching vehicle types for makeId {MakeId}", makeId);

            var response = await _httpClient.GetFromJsonAsync<NhtsaApiResponse<NhtsaVehicleTypeItem>>(
                $"GetVehicleTypesForMakeId/{makeId}?format=json",
                cancellationToken);

            var rawTypes = response?.Results ?? new List<NhtsaVehicleTypeItem>();

            return rawTypes
                .Where(t => !string.IsNullOrWhiteSpace(t.VehicleTypeName))
                .Select(t => new VehicleTypeDto(t.VehicleTypeId, t.VehicleTypeName.Trim()))
                .OrderBy(t => t.VehicleTypeName, StringComparer.OrdinalIgnoreCase)
                .ToList();

        }

        public async Task<List<VehicleModelDto>> GetModelsAsync(
            int makeId,
            int modelYear,
            string? vehicleType = null,
            CancellationToken cancellationToken = default)
        {
            if (makeId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(makeId), "Make ID must be a positive integer.");
            }

            var maxYear = DateTime.UtcNow.Year + 2;
            if (modelYear < 1900 || modelYear > maxYear)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(modelYear),
                    $"Model year must be between 1900 and {maxYear}.");
            }

            var normalizedType = string.IsNullOrWhiteSpace(vehicleType) ? null : vehicleType.Trim();

            _logger.LogInformation(
                "Fetching models for makeId {MakeId}, year {ModelYear}, vehicleType {VehicleType}",
                makeId,
                modelYear,
                normalizedType ?? "(all)");

            var url = normalizedType == null
                ? $"GetModelsForMakeIdYear/makeId/{makeId}/modelyear/{modelYear}?format=json"
                : $"GetModelsForMakeIdYear/makeId/{makeId}/modelyear/{modelYear}/vehicletype/{Uri.EscapeDataString(normalizedType)}?format=json";

            var response = await _httpClient.GetFromJsonAsync<NhtsaApiResponse<NhtsaModelItem>>(
                url,
                cancellationToken);

            var rawModels = response?.Results ?? new List<NhtsaModelItem>();

            // Deduplicate by ModelId since NHTSA can return duplicate entries
            return rawModels
                .Where(m => m.ModelId > 0 && !string.IsNullOrWhiteSpace(m.ModelName))
                .GroupBy(m => m.ModelId)
                .Select(g => g.First())
                .Select(m => new VehicleModelDto(
                    m.MakeId,
                    m.MakeName.Trim(),
                    m.ModelId,
                    m.ModelName.Trim(),
                    m.VehicleTypeId,
                    m.VehicleTypeName?.Trim()))
                .OrderBy(m => m.ModelName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
