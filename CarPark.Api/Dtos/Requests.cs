/*
 * Dtos/Requests.cs
 * -----------------
 * Request DTOs (Data Transfer Objects) are used to represent the JSON payloads
 * sent by clients. We use records to model simple immutable data containers.
 *
 * When using [ApiController], model validation will automatically return 400 Bad Request
 * if required properties are missing or invalid.
 */
using System.ComponentModel.DataAnnotations;

namespace CarPark.Api.Dtos
{
    public record ParkVehicleRequest(
        [property: Required, MinLength(1)]
        string VehicleReg,

        [property: Required, MinLength(1)]
        string VehicleType
    );

    public record ExitVehicleRequest(
        [property: Required, MinLength(1)]
        string VehicleReg
    );
}
