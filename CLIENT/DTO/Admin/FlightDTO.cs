
using System.ComponentModel.DataAnnotations;

namespace CLIENT.DTO.Admin
{
    public class FlightDTO
    {
        [Required(ErrorMessage = "FlightCode is required.")]
        public string FlightCode { get; set; }

        [Required(ErrorMessage = "DepartureAirportId is required.")]
        public int DepartureAirportId { get; set; }
        [Required(ErrorMessage = "ArrivalAirportId is required.")]

        public int ArrivalAirportId { get; set; }
        [Required(ErrorMessage = "EstimatedTime is required.")]
        public TimeSpan EstimatedTime { get; set; }
        [Required(ErrorMessage = "Distance is required.")]
        public int Distance { get; set; }
    }
}
