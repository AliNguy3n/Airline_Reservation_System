using CLIENT.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CLIENT.Models
{
    public class PassengerVIewModel
    {
        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        [DateOfBirthValidationAttribute]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string PhoneNumber { get; set; }

        public string CardNumber { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Nationality is required.")]
        [StringLength(50, ErrorMessage = "Nationality cannot exceed 50 characters.")]
        public string Nationality { get; set; }


        [Required(ErrorMessage = "Baggage information is required.")]
        public string Baggage { get; set; }

        [Required(ErrorMessage = "Meal preference is required.")]
        public string Meal { get; set; }

        [Required(ErrorMessage = "Lounge preference is required.")]
        public string Lounge { get; set; }

        public string DepartureSeat { get; set; }

        public string ReturnSeat { get; set; }

        public int PassengerId { get; set; }
        public int ScheduleId { get; set; }
        public string? TicketNumber { get; set; }
    }
}
