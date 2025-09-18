namespace API.DTO.FlightBooking
{
    public class PassengerViewModel
    {
        public string Gender { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public string PhoneNumber { get; set; }

        public string CardNumber { get; set; }

        public string Address { get; set; }

        public string Nationality { get; set; }

        public string Baggage { get; set; }

        public string Meal { get; set; }

        public string Lounge { get; set; }

        public string DepartureSeat { get; set; }

        public string ReturnSeat { get; set; }

        public int PassengerId { get; set; }
        public int ScheduleId { get; set; }
        public string? TicketNumber { get; set; }
    }
}
