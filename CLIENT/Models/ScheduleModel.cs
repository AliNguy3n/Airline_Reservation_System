using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLIENT.Models
{
    public class ScheduleModel
    {
        [Key]
        public int ScheduleId { get; set; }

        [ForeignKey("Flight")]
        public int FlightId { get; set; }
        public FlightModel Flight { get; set; }

        public DateOnly FDate { get; set; }
        public TimeOnly BoadingTime { get; set; }
        public int Gate { get; set; }

        [ForeignKey("Aircraft")]
        public int AircraftId { get; set; }
        public AircraftModel Aircraft { get; set; }

        public string Status { get; set; }
    }
}
