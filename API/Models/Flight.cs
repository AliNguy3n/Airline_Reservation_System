using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Flight
    {
        [Key]
        public int FlightId { get; set; }
        public string? FlightCode { get; set; }


        [ForeignKey("DepartureAirport")]
        public int DepartureAirportId { get; set; }
        public Airport DepartureAirport { get; set; }


        [ForeignKey("ArrivalAirport")]
        public int ArrivalAirportId { get; set; }
        public Airport ArrivalAirport { get; set; }

        public TimeSpan EstimatedTime { get; set; }
        public int Distance { get; set; }

        public ICollection<Schedule> Schedules { get; set; }
    }
}
