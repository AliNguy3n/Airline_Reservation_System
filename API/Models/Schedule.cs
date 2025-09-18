using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Schedule
    {
        [Key]
        public int ScheduleId { get; set; }

        [ForeignKey("Flight")]
        public int FlightId { get; set; }
        public Flight Flight { get; set; }

        public DateOnly FDate { get; set; }
        public TimeOnly BoadingTime { get; set; }
        public int Gate { get; set; }

        [ForeignKey("Aircraft")]
        public int AircraftId { get; set; }
        public Aircraft Aircraft { get; set; }

        public string? Status { get; set; }

        public ICollection<Ticket> Tickets { get; set; }
    }
}
