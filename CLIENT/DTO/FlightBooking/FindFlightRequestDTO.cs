<<<<<<< HEAD
﻿using CLIENT.Attributes;
using System.ComponentModel.DataAnnotations;

=======
﻿using System.ComponentModel.DataAnnotations;
using CLIENT.Attributes;
>>>>>>> b5b9186 (Done-Latest)
namespace CLIENT.DTO.FlightBooking
{
    public class FindFlightRequestDTO
    {
        [Required(ErrorMessage = "Flight Type is required")]
        public string flightType { get; set; }

        [Range(1, 10, ErrorMessage = "Passengers must be between 1 and 10")]
        public int passenger { get; set; }

        [Required(ErrorMessage = "Departure is required")]
        public string departure { get; set; }

        [Required(ErrorMessage = "Arrival is required")]
        public string arrival { get; set; }

        [Required(ErrorMessage = "Departure Date is required")]
        [DataType(DataType.Date)]
        public DateOnly departureDate { get; set; }

        [DataType(DataType.Date)]
        [ValidateReturnDate("departureDate", ErrorMessage = "Return Date must be after Departure Date")]
        public DateOnly? returnDate { get; set; }
    }
}
