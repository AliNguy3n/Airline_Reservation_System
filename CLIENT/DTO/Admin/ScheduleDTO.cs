using System.ComponentModel.DataAnnotations;

namespace CLIENT.DTO.Admin
{
    public class ScheduleDTO
    {
        [Required(ErrorMessage = "FlightId is required.")]
        public int FlightId { get; set; }
        [Required(ErrorMessage = "FDate is required.")]
        public DateOnly FDate { get; set; }
        [Required(ErrorMessage = "BoadingTime is required.")]
        public TimeOnly BoadingTime { get; set; }
        [Required(ErrorMessage = "Gate is required.")]
        public int Gate { get; set; }
        [Required(ErrorMessage = "AircraftId is required.")]
        public int AircraftId { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; }

    }
}
