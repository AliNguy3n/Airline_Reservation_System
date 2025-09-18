using API.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.DTO.Admin
{
    public class FlightDTO
    {
        public string FlightCode { get; set; }

        public int DepartureAirportId { get; set; }

        public int ArrivalAirportId { get; set; }

        public TimeSpan EstimatedTime { get; set; }
        public int Distance { get; set; }

    }
}
