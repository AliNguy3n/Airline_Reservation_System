using CLIENT.DTO.FlightBooking;
using System.ComponentModel.DataAnnotations;

namespace CLIENT.DTO.User
{
    public class PassengerInformationDTO
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, ErrorMessage = "Password must be at least {2} characters long.", MinimumLength = 2)]
        public string? Password { get; set; }


        [Required(ErrorMessage = "First Name is required.")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required.")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public bool? Gender { get; set; }

        [Required(ErrorMessage = "Age is required.")]
        [Range(5, 100, ErrorMessage = "Age must be between 5 and 100.")]
        public int? Age { get; set; }

        [Required(ErrorMessage = "Credit Card number is required.")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "Credit Card number must be between 8 and 15 characters.")]
        public string? CreditCardNumber { get; set; }
        public int SkyMiles { get; set; }
    }
}
