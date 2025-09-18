namespace CLIENT.DTO.FlightBooking
{
    public class TicketInfoDTO
    {
        public int TicketId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string TicketNumber { get; set; }
        public string AirportCode { get; set; }
        public string ArrivalAirportCode { get; set; }
        public string FlightCode { get; set; }
        public int Gate { get; set; }
        public DateOnly FDate { get; set; }
        public TimeOnly BoardingTime { get; set; }
        public int AirportId { get; set; }
        public string AirportName { get; set; }
        public string AirportCity { get; set; }
        public int ArrivalAirportId { get; set; }
        public string ArrivalAirportName { get; set; }
        public string ArrivalAirportCity { get; set; }
        public string TripType { get; set; }
        public string PaymentStatus { get; set; }
        public string SeatClass { get; set; }
        public int SeatRows { get; set; }
        public string SeatColumns { get; set; }
        public string AircraftGeneric { get; set; }
        public TimeSpan EstimatedTime { get; set; }
    }
}
