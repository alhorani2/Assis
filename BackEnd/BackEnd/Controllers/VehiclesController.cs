using BackEnd.Models;
using BackEnd.Services;
using Microsoft.AspNetCore.Mvc;

namespace BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiclesController : ControllerBase
    {
        private readonly IVehicleService _vehicleService;

        public VehiclesController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        [HttpGet("AllMakes")]
        public async Task<IActionResult> GetMakes(
            [FromQuery] string? search,
            [FromQuery] int? limit,
            CancellationToken cancellationToken)
        {
            if (limit.HasValue && (limit.Value <= 0 || limit.Value > 15000))
            {
                return Problem(
                    title: "Invalid limit parameter",
                    detail: "Limit must be between 1 and 15000.",
                    statusCode: StatusCodes.Status400BadRequest);
            }

            var makes = await _vehicleService.GetMakesAsync(search, limit, cancellationToken);
            return Ok(makes);
        }

        [HttpGet("GetVehicleTypes")]
        public async Task<IActionResult> GetVehicleTypes(
            [FromQuery] int makeId,
            CancellationToken cancellationToken)
        {
            var types = await _vehicleService.GetVehicleTypesForMakeAsync(makeId, cancellationToken);
            return Ok(types);
        }

        [HttpGet("GetModels")]
        public async Task<IActionResult> GetModels(
            int makeId,
            [FromQuery] int year,
            [FromQuery] string? vehicleType,
            CancellationToken cancellationToken)
        {
            var models = await _vehicleService.GetModelsAsync(makeId, year, vehicleType, cancellationToken);
            return Ok(models);
        }
    }
}
