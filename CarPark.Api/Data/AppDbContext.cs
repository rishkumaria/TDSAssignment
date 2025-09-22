/*
 * AppDbContext.cs
 * ----------------
 * EF Core DbContext represents a session with the database.
 * - DbSet<T> properties expose tables.
 * - OnModelCreating is used for configuration and seeding initial data.
 *
 */
using CarPark.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarPark.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ParkingSpace> ParkingSpaces => Set<ParkingSpace>();
        public DbSet<ParkingTicket> ParkingTickets => Set<ParkingTicket>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed 100 parking spaces so the application is ready out-of-the-box.
            // We choose explicit space numbers 1..100 to make "first available" deterministic.
            var spaces = new List<ParkingSpace>();
            for (int i = 1; i <= 100; i++)
            {
                spaces.Add(new ParkingSpace { SpaceNumber = i, IsOccupied = false });
            }
            modelBuilder.Entity<ParkingSpace>().HasData(spaces);

            // Index to quickly find active tickets by vehicle registration
            modelBuilder.Entity<ParkingTicket>().HasIndex(t => new { t.VehicleReg, t.IsActive });
        }
    }
}
