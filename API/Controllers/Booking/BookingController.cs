using API.Data;
using API.DTO.Admin;
using API.DTO.Cart;
using API.DTO.FlightBooking;
using API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace API.Controllers.Booking
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        readonly ARSDBContext ctx;

        public BookingController(ARSDBContext ctx)
        {
            this.ctx = ctx;
        }


        [HttpGet]
        [Route("FindFlights")]
        public async Task<List<FlightBookingDTO>> FindFlights(
            [FromQuery] string departure,
            [FromQuery] string arrival,
            [FromQuery] DateOnly departure_date,
            [FromQuery] DateOnly? return_date = null) // return_date có thể null
        {
            if (string.IsNullOrWhiteSpace(departure) || string.IsNullOrWhiteSpace(arrival))
                throw new ArgumentException("Departure and arrival locations cannot be null or empty.");

            if (departure_date == default)
                throw new ArgumentException("Departure date cannot be default.");

            string queryTemplate = @"
                WITH SeatsStatus AS (
                SELECT 
                Sc.ScheduleId AS ScheduleId,
                Se.Class,
                COUNT(CASE WHEN Ti.SeatId IS NULL THEN 1 END) AS AvailableSeats
                FROM Schedules AS Sc
                JOIN AirCrafts AS Ac ON Sc.AircraftId = Ac.AircraftId
                JOIN Seats AS Se ON Se.AircraftId = Ac.AircraftId
                LEFT JOIN Tickets AS Ti ON Ti.SeatId = Se.SeatId
                WHERE Sc.FDate = @FlightDate
                GROUP BY Sc.ScheduleId, Se.Class
                )
                SELECT 
                Sc.ScheduleId AS ScheduleId,
                Sc.FDate AS FlightDate,
                Sc.Gate,
                Sc.BoadingTime,
                Fl.FlightCode,
                Ac.AircraftCode,
                Ac.AircraftGeneric,
                ApFrom.Name AS FromAirport,
                ApFrom.City AS FromCity,
                ApFrom.Country AS FromCountry,
                ApFrom.AirportCode AS FromAirportCode,
                ApTo.Name AS ToAirport,
                ApTo.City AS ToCity,
                ApTo.Country AS ToCountry,
                ApTo.AirportCode AS ToAirportCode,
                Fl.EstimatedTime,
                Fl.Distance,
                COALESCE(BusinessSeats.AvailableSeats, 0) AS BusinessSeatsAvailable,
                COALESCE(PremiumSeats.AvailableSeats, 0) AS PremiumSeatsAvailable,
                COALESCE(EconomySeats.AvailableSeats, 0) AS EconomySeatsAvailable,
                COALESCE(UP.BusinessRate, 0) AS BusinessRate,
                COALESCE(UP.PremiumRate, 0) AS PremiumRate,
                COALESCE(UP.EconomyRate, 0) AS EconomyRate,
                COALESCE(UP.BaggageRate, 0) AS BaggageRate,  
                COALESCE(UP.PremiumMealRate, 0) AS PremiumMealRate,
                COALESCE(UP.BusinessMealRate, 0) AS BusinessMealRate,
                COALESCE(UP.EconomyMealRate, 0) AS EconomyMealRate,
                COALESCE(UP.LoungePrice, 0) AS LoungePrice
                FROM Schedules AS Sc
                JOIN Flights AS Fl ON Sc.FlightId = Fl.FlightId
                JOIN Airports AS ApFrom ON Fl.DepartureAirportId = ApFrom.AirportId
                JOIN Airports AS ApTo ON Fl.ArrivalAirportId = ApTo.AirportId
                JOIN AirCrafts AS Ac ON Sc.AircraftId = Ac.AircraftId
                LEFT JOIN SeatsStatus AS BusinessSeats ON BusinessSeats.ScheduleId = Sc.ScheduleId AND BusinessSeats.Class = 'Business'
                LEFT JOIN SeatsStatus AS PremiumSeats ON PremiumSeats.ScheduleId = Sc.ScheduleId AND PremiumSeats.Class = 'Premium'
                LEFT JOIN SeatsStatus AS EconomySeats ON EconomySeats.ScheduleId = Sc.ScheduleId AND EconomySeats.Class = 'Economy'
                LEFT JOIN UnitPrices AS UP ON 1=1
                WHERE Sc.FDate = @FlightDate
                AND ApFrom.Name = @FromLocation
                AND ApTo.Name = @ToLocation
                ORDER BY Sc.FDate, Sc.Gate;";

            var parametersDp = new[]
            {
                new SqlParameter("@FlightDate", departure_date.ToDateTime(TimeOnly.MinValue)),
                new SqlParameter("@FromLocation", departure),
                new SqlParameter("@ToLocation", arrival)
            };

            var departureResults = await ExecuteFlightQuery(queryTemplate, parametersDp);

            if (return_date.HasValue)
            {
                var parametersRt = new[]
                {
                    new SqlParameter("@FlightDate", return_date.Value.ToDateTime(TimeOnly.MinValue)),
                    new SqlParameter("@FromLocation", arrival),
                    new SqlParameter("@ToLocation", departure)
                };

                var returnResults = await ExecuteFlightQuery(queryTemplate, parametersRt);
                departureResults.AddRange(returnResults);
            }

            return departureResults;
        }

        private async Task<List<FlightBookingDTO>> ExecuteFlightQuery(string query, SqlParameter[] parameters)
        {
            return await ctx.FlightBookingDTO
                .FromSqlRaw(query, parameters)
                .ToListAsync();
        }




        [HttpGet]
        [Route("SeatStatus/{Schedule}")]
        public async Task<List<SeatStatusDTO>> GetSeatsStatus(int Schedule)
        {
            Console.WriteLine("Schedule:" + Schedule);
            var query = @"select Se.SeatId, Se.Class, Se.SColumns, Se.SRows, Ti.TicketId
                        From Schedules as Sc
                        Join AirCrafts as Ac on Sc.AircraftId = Ac.AircraftId
                        Join Seats as Se on Se.AircraftId = Ac.AircraftId 
                        Left Join Tickets as Ti on Ti.SeatId = Se.SeatId
                        Where Sc.ScheduleId =@Schedule ";
            var parameters = new[]
            {
                new SqlParameter("@Schedule", Schedule),
            };
            var results = await ctx.SeatStatusDTO
                .FromSqlRaw(query, parameters)
                .ToListAsync();

            return results;
        }


        [HttpGet]
        [Route("FlightInfo/{Schedule}")]
        public async Task<List<FlightInfoDTO>> GetFlightInfo(int Schedule)
        {
            var query = @"SELECT 
                            Sc.FDate AS FlightDate,
                            Sc.Gate,
                            Sc.BoadingTime,
                            Fl.FlightCode,
                            Ac.AircraftGeneric,
                            ApFrom.Name AS FromAirport,
                            ApFrom.City AS FromCity,
                            ApTo.Name AS ToAirport,
                            ApTo.City AS ToCity,
                            Fl.EstimatedTime,
                            Fl.Distance
                        FROM Schedules AS Sc
                        JOIN Flights AS Fl ON Sc.FlightId = Fl.FlightId
                        JOIN Airports AS ApFrom ON Fl.DepartureAirportId = ApFrom.AirportId
                        JOIN Airports AS ApTo ON Fl.ArrivalAirportId = ApTo.AirportId
                        JOIN AirCrafts AS Ac ON Sc.AircraftId = Ac.AircraftId
                        WHERE Sc.ScheduleId = @Schedule";
            var parameters = new[]
            {
                new SqlParameter("@Schedule", Schedule),
            };
            var results = await ctx.FlightInfoDTO
                .FromSqlRaw(query, parameters)
                .ToListAsync();

            return results;
        }


        [HttpPost]
        [Route("RegisterPassenger")]
        public async Task<IActionResult> RegisterPassenger(PassengerViewModel pass)
        {
            Console.WriteLine("RegisterPassenger duoc goi");

            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var age = AgeCalculator.CalculateAge(pass.DateOfBirth);
                var gender = string.Equals(pass.Gender, "Male", StringComparison.OrdinalIgnoreCase);
                var passenger = new Passenger
                {
                    FirstName = pass.FirstName,
                    LastName = pass.LastName,
                    Address = pass.Address,
                    Phone = pass.PhoneNumber,
                    Gender = gender,
                    Age = age,
                    CreditCardNumber = pass.CardNumber,
                    SkyMiles = 0
                };

                ctx.Passengers.Add(passenger);
                await ctx.SaveChangesAsync();

                return Ok(passenger.PassengerId);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPost]
        [Route("RegisterTicket/{triptype}")]
        public async Task<IActionResult> RegisterTicket(PassengerViewModel pass, string triptype)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var seatId = Convert.ToInt32(pass.DepartureSeat);
                var ticket = new Ticket
                {
                    TicketNumber = pass.TicketNumber,
                    PassengerId = pass.PassengerId,
                    ScheduleId = pass.ScheduleId,
                    Status = "Scheduled",
                    SeatId = seatId,
                    TicketType = "Departure",
                    TripType = triptype,
                    Baggage = pass.Baggage,
                    Meal = pass.Meal,
                    Note = "None",
                    PaymentStatus = "Pending",
                    TicketTime = DateTime.Now
                };


                ctx.Tickets.Add(ticket);
                await ctx.SaveChangesAsync();

                return Ok(ticket.TicketId);
            }
            catch (Exception ex)
            {
                // Ghi log lỗi ở đây
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetTicketsByNumber/{ticketNumber}")]
        public async Task<IActionResult> GetTicketsByNumber(string ticketNumber)
        {

            try
            {
                var tickets = await ctx.Tickets.Where(t => t.TicketNumber == ticketNumber).ToListAsync();
                if (ticketNumber == null)
                {
                    return NotFound(new { message = "No tickets found for the provided ticket number." });
                }
                return Ok(tickets);

            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet]
        [Route("Payment/{ticketNumber}")]
        public async Task<IActionResult> GetPaymentTicket(string ticketNumber)
        {
            var unitPrice = await ctx.UnitPrices.FirstOrDefaultAsync();
            if (unitPrice == null)
                return NotFound("Unit price data not found.");

            var tickets = await ctx.Tickets
                .Include(t => t.Schedule)
                .ThenInclude(s => s.Flight)
                .Include(t => t.Seat)
                .Where(t => t.TicketNumber == ticketNumber)
                .ToListAsync();

            if (!tickets.Any())
                return NotFound($"No tickets found with number: {ticketNumber}");

            decimal total = 0;

            foreach (var ticketInfo in tickets)
            {
                var distance = ticketInfo.Schedule?.Flight?.Distance ?? 0;
                var seatClass = ticketInfo.Seat?.Class;

                if (distance == 0 || string.IsNullOrEmpty(seatClass))
                    return BadRequest("Invalid flight or seat information.");

                var classRate = seatClass switch
                {
                    "Business" => unitPrice.BusinessRate ?? 0,
                    "Premium" => unitPrice.PremiumRate ?? 0,
                    _ => unitPrice.EconomyRate ?? 0
                };

                if (!int.TryParse(ticketInfo.Baggage, out var baggageCount))
                    baggageCount = 0;

                var mealPrice = ticketInfo.Meal switch
                {
                    "Premium meal" => unitPrice.PremiumMealRate ?? 0,
                    "Business meal" => unitPrice.BusinessMealRate ?? 0,
                    _ => unitPrice.EconomyMealRate ?? 0
                };

                total += distance * classRate + baggageCount * (unitPrice.BaggageRate ?? 0) + mealPrice;
            }

            return Ok(total);
        }


        public static class AgeCalculator
        {
            public static int CalculateAge(DateOnly dateOfBirth)
            {
                var today = DateTime.Today;

                // Chuyển đổi DateOnly thành DateTime
                var dob = dateOfBirth.ToDateTime(TimeOnly.MinValue);

                int age = today.Year - dob.Year;

                // Điều chỉnh nếu chưa qua ngày sinh trong năm hiện tại
                if (today < dob.AddYears(age))
                {
                    age--;
                }

                return age;
            }
        }



        [HttpGet]
        [Route("GetSuggestedPrice/{ScheduleId}/{Class}")]
        public async Task<decimal> GetSuggestedPrice(int ScheduleId, string Class)
        {
            var distanceRecord = await ctx.Schedules
                                        .Include(sc => sc.Flight)
                                        .Where(sc => sc.ScheduleId == ScheduleId)
                                        .SingleOrDefaultAsync();

            var unitPrice = await ctx.UnitPrices.SingleOrDefaultAsync();
            var classRate = Class switch
            {
                "Business" => unitPrice.BusinessRate ?? 0,
                "Premium" => unitPrice.PremiumRate ?? 0,
                _ => unitPrice.EconomyRate ?? 0,
            };
            decimal rateTime = (distanceRecord.BoadingTime >= TimeOnly.Parse("18:00:00") ? (decimal)0.9 : 1);
            decimal result = 0;
            result = (distanceRecord.Flight.Distance) * classRate * rateTime;
            return result;
        }

        [HttpGet]
        [Route("GetSuggestedPrice/{ScheduleId}/{Class}")]
        public async Task<decimal> GetSuggestedPrice(int ScheduleId, string Class)
        {
            var distanceRecord = await ctx.Schedules
                                        .Include(sc => sc.Flight)
                                        .Where(sc => sc.ScheduleId == ScheduleId)
                                        .SingleOrDefaultAsync();

            var unitPrice = await ctx.UnitPrices.SingleOrDefaultAsync();
            var classRate = Class switch
            {
                "Business" => unitPrice.BusinessRate ?? 0,
                "Premium" => unitPrice.PremiumRate ?? 0,
                _ => unitPrice.EconomyRate ?? 0,
            };
            decimal rateTime = (distanceRecord.BoadingTime >= TimeOnly.Parse("18:00:00") ? (decimal)0.9 : 1);
            decimal result = 0;
            result = (distanceRecord.Flight.Distance) * classRate * rateTime;
            return result;
        }
    }
}