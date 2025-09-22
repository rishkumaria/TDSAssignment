/*
 * ParkingService.cs
 * -----------------
 * This class contains the core business logic:
 * - Park a vehicle into the first available space.
 * - Return capacity information.
 * - Compute charges when a vehicle exits and free the space.
 *
 */
using CarPark.Api.Data;
using CarPark.Api.Dtos;
using CarPark.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarPark.Api.Services
{
    public interface IParkingService
    {
        Task<ParkVehicleResponse> ParkAsync(ParkVehicleRequest request, CancellationToken ct);
        Task<CapacityResponse> GetCapacityAsync(CancellationToken ct);
        Task<ExitVehicleResponse> ExitAsync(ExitVehicleRequest request, CancellationToken ct);
    }

    public class ParkingService : IParkingService
    {
        private readonly AppDbContext _db;

        // Inject the DbContext via constructor for dependency injection (DI).
        public ParkingService(AppDbContext db)
        {
            _db = db;
        }

        /*
         * ParkAsync:
         * - Validate inputs (throw ArgumentException for bad input -> mapped to 400 by middleware)
         * - Ensure the vehicle is not already parked -> throw InvalidOperationException -> 409 Conflict
         * - Find the lowest-numbered free space and mark it occupied
         * - Create a ParkingTicket to record the session and save to DB
         */
        public async Task<ParkVehicleResponse> ParkAsync(ParkVehicleRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.VehicleReg)) throw new ArgumentException("VehicleReg is required");
            if (!Enum.TryParse<VehicleType>(request.VehicleType, true, out var vehicleType))
                throw new ArgumentException("VehicleType must be Small, Medium, or Large");

            // Normalize registration to avoid duplicates due to lowercase/whitespace.
            var normalized = request.VehicleReg.Trim().ToUpperInvariant();

            // Check for an active ticket for this vehicle
            var exists = await _db.ParkingTickets.AnyAsync(t => t.VehicleReg == normalized && t.IsActive, ct);
            if (exists) throw new InvalidOperationException("Vehicle is already parked");

            // Find the first free space by ordering by SpaceNumber.
            var space = await _db.ParkingSpaces
                .Where(s => !s.IsOccupied)
                .OrderBy(s => s.SpaceNumber)
                .FirstOrDefaultAsync(ct);

            if (space is null) throw new InvalidOperationException("No spaces available");

            // Mark space occupied and create a ticket
            space.IsOccupied = true;
            var ticket = new ParkingTicket
            {
                VehicleReg = normalized,
                VehicleType = vehicleType,
                SpaceNumber = space.SpaceNumber,
                TimeIn = DateTime.UtcNow,
                IsActive = true
            };
            _db.ParkingTickets.Add(ticket);
            await _db.SaveChangesAsync(ct);

            return new ParkVehicleResponse(ticket.VehicleReg, space.SpaceNumber, ticket.TimeIn);
        }

        /*
         * GetCapacityAsync:
         * - Return available and occupied counts.
         * - Counting uses the ParkingSpaces table to ensure we reflect current occupancy.
         */
        public async Task<CapacityResponse> GetCapacityAsync(CancellationToken ct)
        {
            var occupied = await _db.ParkingSpaces.CountAsync(s => s.IsOccupied, ct);
            var total = await _db.ParkingSpaces.CountAsync(ct);
            return new CapacityResponse(total - occupied, occupied);
        }

        /*
         * ExitAsync:
         * - Find the active ticket for the vehicle (most recent if duplicates)
         * - Compute minutes parked (round up partial minutes)
         * - Base charge: per-minute rate depending on VehicleType
         * - Surcharge: every 5 minutes adds £1 (floor(minutes/5) blocks)
         * - Free the space and close the ticket (IsActive = false)
         */
        public async Task<ExitVehicleResponse> ExitAsync(ExitVehicleRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.VehicleReg)) throw new ArgumentException("VehicleReg is required");
            var normalized = request.VehicleReg.Trim().ToUpperInvariant();

            var ticket = await _db.ParkingTickets
                .Where(t => t.VehicleReg == normalized && t.IsActive)
                .OrderByDescending(t => t.TimeIn)
                .FirstOrDefaultAsync(ct);

            if (ticket is null) throw new InvalidOperationException("Vehicle is not currently parked");

            var now = DateTime.UtcNow;
            ticket.TimeOut = now;
            ticket.IsActive = false;

            // Calculate duration in whole minutes (round up partial minutes)
            var minutes = Math.Ceiling((now - ticket.TimeIn).TotalMinutes);

            // Determine per-minute rate
            var rate = ticket.VehicleType switch
            {
                VehicleType.Small => 0.10,
                VehicleType.Medium => 0.20,
                VehicleType.Large => 0.40,
                _ => 0.10
            };

            // Base amount = rate * minutes
            var baseCharge = rate * minutes;

            // Surcharge: every 5 minute block adds £1. Use floor(minutes / 5).
            var fiveMinBlocks = Math.Floor(minutes / 5.0);
            var surcharge = fiveMinBlocks * 1.0;

            // Round to 2 decimal places for currency representation.
            var total = Math.Round(baseCharge + surcharge, 2, MidpointRounding.AwayFromZero);

            // Free the parking space
            var space = await _db.ParkingSpaces.FirstAsync(s => s.SpaceNumber == ticket.SpaceNumber, ct);
            space.IsOccupied = false;

            await _db.SaveChangesAsync(ct);

            return new ExitVehicleResponse(ticket.VehicleReg, total, ticket.TimeIn, now);
        }
    }
}
