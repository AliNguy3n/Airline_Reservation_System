using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Aircraft
    {
        [Key]
        public int AircraftId { get; set; }
        public string? AircraftCode { get; set; }
        public string? AircraftGeneric { get; set; }

        public ICollection<Seat> Seats { get; set; }
        public ICollection<Schedule> Schedules { get; set; }
    }
}
