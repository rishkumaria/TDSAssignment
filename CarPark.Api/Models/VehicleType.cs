/*
 * VehicleType.cs
 * ----------------
 * Simple enum to represent the size classification for vehicles.
 *
 * We use an enum to avoid using "magic strings" throughout the codebase.
 * Enums are strongly typed and easier to test and refactor.
 */
namespace CarPark.Api.Models
{
    public enum VehicleType
    {
        Small = 0,   // e.g., motorcycles, compact cars
        Medium = 1,  // e.g., sedans, small SUVs
        Large = 2    // e.g., large SUVs, vans
    }
}
