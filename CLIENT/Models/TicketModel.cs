using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLIENT.Models
{
    public class TicketModel
    {
        [Key]
        public int TicketId { get; set; }
        public string TicketNumber { get; set; }

        [ForeignKey("Passenger")]
        public int PassengerId { get; set; }
        public PassengerModel Passenger { get; set; }

        [ForeignKey("Schedule")]
        public int ScheduleId { get; set; }
        public ScheduleModel Schedule { get; set; }

        public string Status { get; set; }

        [ForeignKey("Seat")]
        public int SeatId { get; set; }
        public SeatsModel Seat { get; set; }

        public string TicketType { get; set; }
        public string TripType { get; set; }
        public string Baggage { get; set; }
        public string Meal { get; set; }
        public string Note { get; set; }

        public string PaymentStatus { get; set; }
        public DateTime TicketTime { get; set; }
        public DateTime? PaymentTime { get; set; }
    }
}
