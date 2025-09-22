/*
 * ParkingSpace.cs
 * ----------------
 * Represents an individual parking space in the car park.
 *
 */
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarPark.Api.Models
{
    public class ParkingSpace
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SpaceNumber { get; set; }

        // true if a vehicle currently occupies this space
        public bool IsOccupied { get; set; }
    }
}
