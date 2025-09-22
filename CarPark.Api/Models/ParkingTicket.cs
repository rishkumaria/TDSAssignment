/*
 * ParkingTicket.cs
 * -----------------
 * Represents a parking session (ticket) for a vehicle.
 *
 * Important fields:
 * - VehicleReg: the unique registration plate (string)
 * - VehicleType: enum indicating size class
 * - TimeIn/TimeOut: used for computing the parking duration/charge
 * - IsActive: indicates whether the ticket is still open (vehicle hasn't exited)
 *
 */
using System.ComponentModel.DataAnnotations;

namespace CarPark.Api.Models
{
    public class ParkingTicket
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(64)]
        public string VehicleReg { get; set; } = default!;

        [Required]
        public VehicleType VehicleType { get; set; }

        public int SpaceNumber { get; set; }

        public DateTime TimeIn { get; set; }

        public DateTime? TimeOut { get; set; }

        // If true, the ticket is an open (active) parking session.
        public bool IsActive { get; set; } = true;
    }
}
