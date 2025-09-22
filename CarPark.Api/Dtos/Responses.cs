/*
 * Dtos/Responses.cs
 * ------------------
 * Response DTOs define the JSON returned to clients. Using concise records keeps the code clean.
 *
 * IMPORTANT: The property names must match the task specification exactly, e.g.
 * ParkVehicleResponse must contain VehicleReg, SpaceNumber and TimeIn.
 */
namespace CarPark.Api.Dtos
{
    public record ParkVehicleResponse(string VehicleReg, int SpaceNumber, DateTime TimeIn);
    public record CapacityResponse(int AvailableSpaces, int OccupiedSpaces);
    public record ExitVehicleResponse(string VehicleReg, double VehicleCharge, DateTime TimeIn, DateTime TimeOut);
}
