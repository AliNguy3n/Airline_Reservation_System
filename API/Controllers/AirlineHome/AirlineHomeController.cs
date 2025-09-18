using API.Data;
using API.Models;
using API.DTO.FlightBooking;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers.AirlineHome
{
    [Route("api/[controller]")]
    [ApiController]
    public class AirlineHomeController : ControllerBase
    {
        readonly ARSDBContext ctx;

        public AirlineHomeController(ARSDBContext ctx)
        {
            this.ctx = ctx;
        }

        [HttpGet]
        [Route("AllDepartures")]
        public async Task<ActionResult<List<Airport>>> GetDepartures()
        {
            return Ok(await ctx.Airports.ToListAsync());
        }

        [HttpGet]
        [Route("AllArrivals")]
        public async Task<ActionResult<List<Airport>>> GetArrivals()
        {

            return Ok(await ctx.Airports.ToListAsync());
        }

        // Checkin Flight
        [HttpPost]
        [Route("get-ticket-checkin")]
        public async Task<IActionResult> GetCheckinInfo([FromBody] CheckinDTO dto)
        {
            var ticketInfo = await ctx.Tickets
                .Where(t => t.TicketNumber == dto.TicketNumber  && t.Passenger.LastName == dto.LastName)
                .Include(t => t.Passenger)
                .Include(t => t.Schedule)
                    .ThenInclude(s => s.Flight)
                        .ThenInclude(f => f.DepartureAirport)
                .Include(t => t.Schedule)
                    .ThenInclude(s => s.Flight)
                        .ThenInclude(f => f.ArrivalAirport)
                .Include(t => t.Seat)
                .Select(t => new
                {
                    t.TicketId,
                    t.Passenger.FirstName,
                    t.Passenger.LastName,
                    t.TicketNumber,
                    FDate = t.Schedule.FDate,
                    Gate = t.Schedule.Gate,
                    BoardingTime = t.Schedule.BoadingTime,
                    FlightCode = t.Schedule.Flight.FlightCode,
                    AirportId = t.Schedule.Flight.DepartureAirport.AirportId,
                    AirportCode = t.Schedule.Flight.DepartureAirport.AirportCode,
                    AirportName = t.Schedule.Flight.DepartureAirport.Name,
                    AirportCity = t.Schedule.Flight.DepartureAirport.City,
                    ArrivalAirportId = t.Schedule.Flight.ArrivalAirport.AirportId,
                    ArrivalAirportCode = t.Schedule.Flight.ArrivalAirport.AirportCode,
                    ArrivalAirportName = t.Schedule.Flight.ArrivalAirport.Name,
                    ArrivalAirportCity = t.Schedule.Flight.ArrivalAirport.City,
                    SeatClass = t.Seat.Class,
                    SeatColumns = t.Seat.SColumns,
                    SeatRows = t.Seat.SRows,
                    AircraftGeneric = t.Schedule.Aircraft.AircraftGeneric,
                    t.PaymentStatus,
                    t.TripType,
                    EstimatedTime = t.Schedule.Flight.EstimatedTime
                })
                .ToListAsync();

            if (ticketInfo == null)
            {
                return NotFound(new { message = "Not found ticket" });
            }

            return Ok(ticketInfo);
        }

        // Flight Status
        [HttpPost]
        [Route("get-ticket-info")]
        public async Task<IActionResult> GetTicketInfo([FromBody] FlightStatusDTO dto)
        {
            var ticketInfo = await ctx.Tickets
                .Where(t => t.TicketNumber == dto.TicketNumber &&t.Passenger.FirstName == dto.FirstName && t.Passenger.LastName == dto.LastName)
                .Include(t => t.Passenger)
                .Include(t => t.Schedule)
                    .ThenInclude(s => s.Flight)
                        .ThenInclude(f => f.DepartureAirport)
                .Include(t => t.Schedule)
                    .ThenInclude(s => s.Flight)
                        .ThenInclude(f => f.ArrivalAirport)
                .Include(t => t.Seat)
                .Select(t => new
                {
                    t.Passenger.FirstName,
                    t.Passenger.LastName,
                    t.TicketNumber,
                    FDate = t.Schedule.FDate,
                    Gate = t.Schedule.Gate,
                    BoardingTime = t.Schedule.BoadingTime,
                    AirportId = t.Schedule.Flight.DepartureAirport.AirportId,
                    AirportCode = t.Schedule.Flight.DepartureAirport.AirportCode,
                    AirportName = t.Schedule.Flight.DepartureAirport.Name,
                    AirportCity = t.Schedule.Flight.DepartureAirport.City,
                    ArrivalAirportId = t.Schedule.Flight.ArrivalAirport.AirportId,
                    ArrivalAirportCode = t.Schedule.Flight.ArrivalAirport.AirportCode,
                    ArrivalAirportName = t.Schedule.Flight.ArrivalAirport.Name,
                    ArrivalAirportCity = t.Schedule.Flight.ArrivalAirport.City,
                    SeatClass = t.Seat.Class,
                    SeatColumns = t.Seat.SColumns,
                    SeatRows = t.Seat.SRows,
                    AircarftGeneric = t.Schedule.Aircraft.AircraftGeneric,
                    t.PaymentStatus,
                    t.TripType,
                    EstimatedTime = t.Schedule.Flight.EstimatedTime
                })
                .ToListAsync();

            if (ticketInfo == null)
            {
                return NotFound(new { message = "Not found ticket" });
            }

            return Ok(ticketInfo);
        }
    }
}
