/*
 * ParkingController.cs
 * --------------------
 * This ApiController exposes the three endpoints required by the take-home task:
 * - POST /parking        -> Park a vehicle in the first available space.
 * - GET  /parking        -> Get available and occupied counts.
 * - POST /parking/exit   -> Exit a vehicle, compute charge, and free the space.
 */
using CarPark.Api.Dtos;
using CarPark.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarPark.Api.Controllers
{
    [ApiController] // Enables automatic model validation: invalid models -> 400 Bad Request
    [Route("[controller]")]
    public class ParkingController : ControllerBase
    {
        private readonly IParkingService _service;
        private readonly ILogger<ParkingController> _logger;

        // The controller receives dependencies through constructor injection.
        public ParkingController(IParkingService service, ILogger<ParkingController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Parks a vehicle into the first available space.
        /// Request body must include VehicleReg and VehicleType (Small/Medium/Large).
        /// </summary>
        /// <returns>ParkVehicleResponse with registration, space number and time in.</returns>
        [HttpPost]
        [Route("/parking")]
        [ProducesResponseType(typeof(ParkVehicleResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Park([FromBody] ParkVehicleRequest request, CancellationToken ct)
        {
            // Model validation is automatic when using [ApiController].
            var result = await _service.ParkAsync(request, ct);
            return Ok(result);
        }

        /// <summary>
        /// Returns counts of available and occupied spaces.
        /// </summary>
        [HttpGet]
        [Route("/parking")]
        [ProducesResponseType(typeof(CapacityResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCapacity(CancellationToken ct)
        {
            var result = await _service.GetCapacityAsync(ct);
            return Ok(result);
        }

        /// <summary>
        /// Exits a vehicle and computes its parking charge.
        /// Request body contains VehicleReg. The response returns VehicleCharge and times.
        /// </summary>
        [HttpPost]
        [Route("/parking/exit")]
        [ProducesResponseType(typeof(ExitVehicleResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Exit([FromBody] ExitVehicleRequest request, CancellationToken ct)
        {
            var result = await _service.ExitAsync(request, ct);
            return Ok(result);
        }
    }
}
