using System.ComponentModel.DataAnnotations;

namespace API.DTO.FlightBooking
{
    public class FlightBookingDTO
    {
        public int ScheduleId { get; set; }
        public DateOnly FlightDate { get; set; }
        public int Gate { get; set; }
        public TimeOnly BoadingTime { get; set; }
        public string FlightCode { get; set; }
        public string AircraftCode { get; set; }
        public string AircraftGeneric { get; set; }
        public string FromAirport { get; set; }
        public string FromCity { get; set; }
        public string FromCountry { get; set; }
        public string FromAirportCode { get; set; }
        public string ToAirport { get; set; }
        public string ToCity { get; set; }
        public string ToCountry { get; set; }
        public string ToAirportCode { get; set; }
        public TimeOnly EstimatedTime { get; set; }
        public int Distance { get; set; }
        public int BusinessSeatsAvailable { get; set; }
        public int PremiumSeatsAvailable { get; set; }
        public int EconomySeatsAvailable { get; set; }

        public decimal? BusinessRate { get; set; }
        public decimal? PremiumRate { get; set; }
        public decimal? EconomyRate { get; set; }
        public decimal? BaggageRate { get; set; }
        public decimal? PremiumMealRate { get; set; }
        public decimal? BusinessMealRate { get; set; }
        public decimal? EconomyMealRate { get; set; }
        public decimal? LoungePrice { get; set; }
    }
}
