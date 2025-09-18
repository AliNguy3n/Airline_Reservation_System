namespace API.DTO.FlightBooking
{
    public class FlightInfoDTO
    {
        public DateOnly FlightDate { get; set; }
        public int Gate { get; set; }
        public TimeOnly BoadingTime { get; set; }
        public string FlightCode { get; set; }
        public string FromAirport { get; set; }
        public string ToAirport { get; set; }
        public TimeOnly EstimatedTime { get; set; }
    }
}
