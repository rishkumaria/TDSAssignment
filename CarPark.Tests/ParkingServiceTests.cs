/*
 * ParkingServiceTests.cs
 * ----------------------
 * Unit tests focusing on the ParkingService business logic.
 * These tests use EF Core InMemory provider for isolation and speed.
 *
 * Students: unit tests should be small, deterministic, and not depend on external resources.
 */
using CarPark.Api.Data;
using CarPark.Api.Dtos;
using CarPark.Api.Models;
using CarPark.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ParkingServiceTests
{
    // Helper to create a new isolated in-memory context for each test.
    private static AppDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(options);

        // Seed 3 spaces to keep tests fast and deterministic.
        db.ParkingSpaces.AddRange(
            new ParkingSpace{ SpaceNumber=1, IsOccupied=false},
            new ParkingSpace{ SpaceNumber=2, IsOccupied=false},
            new ParkingSpace{ SpaceNumber=3, IsOccupied=false}
        );
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task Allocates_First_Free_Space()
    {
        using var db = NewDb();
        var svc = new ParkingService(db);

        // First park should get space 1
        var res = await svc.ParkAsync(new ParkVehicleRequest("ABC123","Small"), default);
        Assert.Equal(1, res.SpaceNumber);

        // Second park should get space 2
        var res2 = await svc.ParkAsync(new ParkVehicleRequest("DEF456","Large"), default);
        Assert.Equal(2, res2.SpaceNumber);
    }

    [Fact]
    public async Task Calculates_Charge_With_Surcharge()
    {
        using var db = NewDb();
        var svc = new ParkingService(db);

        var park = await svc.ParkAsync(new ParkVehicleRequest("ABC123","Medium"), default);
        var ticket = db.ParkingTickets.Single(t => t.VehicleReg=="ABC123");

        // Simulate the vehicle being parked for 16 minutes
        ticket.TimeIn = DateTime.UtcNow.AddMinutes(-16);
        await db.SaveChangesAsync();

        var exit = await svc.ExitAsync(new ExitVehicleRequest("ABC123"), default);

        // Base: 0.20 * 16 = 3.20
        // Surcharge: floor(16/5)=3 => £3
        // Total: 6.20
        Assert.Equal(6.20, exit.VehicleCharge, 2);
    }
}
