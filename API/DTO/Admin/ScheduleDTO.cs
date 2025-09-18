using API.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.DTO.Admin
{
    public class ScheduleDTO
    {
        public int FlightId { get; set; }

        public DateOnly FDate { get; set; }
        public TimeOnly BoadingTime { get; set; }
        public int Gate { get; set; }

        public int AircraftId { get; set; }

        public string Status { get; set; }
    }
}
