using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CLIENT.Models
{
    public class FlightModel
    {
        [Key]
        public int FlightId { get; set; }
        public string FlightCode { get; set; }


        [ForeignKey("DepartureAirport")]
        public int DepartureAirportId { get; set; }
        public AirportModel DepartureAirport { get; set; }


        [ForeignKey("ArrivalAirport")]
        public int ArrivalAirportId { get; set; }
        public AirportModel ArrivalAirport { get; set; }

        public TimeSpan EstimatedTime { get; set; }
        public int Distance { get; set; }

        public ICollection<ScheduleModel> Schedules { get; set; }
    }
}
