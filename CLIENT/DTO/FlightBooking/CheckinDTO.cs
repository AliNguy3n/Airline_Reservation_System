using System.ComponentModel.DataAnnotations;

namespace CLIENT.DTO.FlightBooking
{
    public class CheckinDTO
    {
        [Required(ErrorMessage = "TicketNumber is required.")]
        public string? TicketNumber { get; set; }
        [Required(ErrorMessage = "LastName is required.")]
        public string? LastName { get; set; }
    }
}
