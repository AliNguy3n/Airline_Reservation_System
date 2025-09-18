namespace CLIENT.DTO.FlightBooking
{
    public class FlightBookingDTO
    {
        public int ScheduleId1 { get; set; }
        public DateOnly FlightDate1 { get; set; }
        public TimeOnly BoadingTime1 { get; set; }
        public string FlightName1 { get; set; }
        public string AircraftGeneric1 { get; set; }
        public string FromAirport1 { get; set; }
        public string FromCity1 { get; set; }
        public string FromCountry1 { get; set; }
        public string ToAirport1 { get; set; }
        public string ToCity1 { get; set; }
        public string ToCountry1 { get; set; }
        public TimeOnly EstimatedTime1 { get; set; }
        public int Distance1 { get; set; }
        public int AvailableBusinessSeats1 { get; set; }
        public int AvailablePremiumSeats1 { get; set; }
        public int AvailableEconomySeats1 { get; set; }
        public int BusinessPrice { get; set; }
        public int PremiumPrice { get; set; }
        public int EconomyPrice { get; set; }

        public int? ScheduleId2 { get; set; }
        public DateOnly? FlightDate2 { get; set; }
        public TimeOnly BoadingTime2 { get; set; }
        public string? FlightName2 { get; set; }
        public string? AircraftGeneric2 { get; set; }
        public string? FromAirport2 { get; set; }
        public string? FromCity2 { get; set; }
        public string? FromCountry2 { get; set; }
        public string? ToAirport2 { get; set; }
        public string? ToCity2 { get; set; }
        public string? ToCountry2 { get; set; }
        public TimeOnly EstimatedTime2 { get; set; }
        public int? Distance2 { get; set; }
        public int? AvailableBusinessSeats2 { get; set; }
        public int? AvailablePremiumSeats2 { get; set; }
        public int? AvailableEconomySeats2 { get; set; }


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
