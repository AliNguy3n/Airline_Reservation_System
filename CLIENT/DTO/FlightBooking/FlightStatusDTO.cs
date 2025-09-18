using System.ComponentModel.DataAnnotations;

namespace CLIENT.DTO.FlightBooking
{
    public class FlightStatusDTO
    {
        [Required(ErrorMessage = "TicketNumber is required.")]
        public string? TicketNumber { get; set; }
        [Required(ErrorMessage = "FirstName is required.")]
        public string? FirstName { get; set; }
        [Required(ErrorMessage = "LastName is required.")]
        public string? LastName { get; set; }
    }
}
