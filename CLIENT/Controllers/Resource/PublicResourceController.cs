using CLIENT.Services.Resource;
using Microsoft.AspNetCore.Mvc;

namespace CLIENT.Controllers.Resource
{
    public class PublicResourceController : Controller
    {
        readonly IPublicResourceService service;

        public PublicResourceController(IPublicResourceService service)
        {
            this.service = service;
        }

        [HttpGet]
        [Route("publicresource/img/{img}")]
        public async Task<IActionResult> GetImgage(string img)
        {
            var response = await service.GetImage(img);

            if (response.ImageBytes == null)
            {
                return NotFound();
            }
            return File(response.ImageBytes, response.ContentType);
        }

        //public async Task<List<FlightScheduleDTO>> GetFlightSchedules(DateTime flightDate, string fromAirport, string toAirport)
        //{
        //    var query = from sc in _context.Schedules
        //                join fl in _context.Flights on sc.FlightId equals fl.Id
        //                join apFrom in _context.Airports on fl.FromAirportId equals apFrom.Id
        //                join apTo in _context.Airports on fl.ToAirportId equals apTo.Id
        //                join ac in _context.Aircrafts on sc.AircraftId equals ac.AircraftId
        //                where sc.Date == flightDate
        //                      && apFrom.Name == fromAirport
        //                      && apTo.Name == toAirport
        //                orderby sc.Date, sc.Gate
        //                select new FlightScheduleDTO
        //                {
        //                    ScheduleId = sc.Id,
        //                    FlightDate = sc.Date,
        //                    Gate = sc.Gate,
        //                    BoardingTime = sc.BoardingTime,
        //                    FlightName = fl.FlightName,
        //                    AircraftName = ac.AircraftName,
        //                    AircraftGeneric = ac.AircraftGeneric,
        //                    FromAirport = apFrom.Name,
        //                    FromCity = apFrom.City,
        //                    FromCountry = apFrom.Country,
        //                    FromAirportCode = apFrom.AirportCode,
        //                    ToAirport = apTo.Name,
        //                    ToCity = apTo.City,
        //                    ToCountry = apTo.Country,
        //                    ToAirportCode = apTo.AirportCode,
        //                    EstimatedTime = fl.EstimatedTime,
        //                    Distance = fl.Distance,
        //                    AvailableBusinessSeats = _context.Seats
        //                        .Where(se => se.AircraftId == ac.AircraftId && se.Class == "Business")
        //                        .GroupJoin(_context.Tickets,
        //                            se => new { se.Id, sc.Id },
        //                            ti => new { ti.SeatId, ti.ScheduleId },
        //                            (se, tickets) => new { se, tickets })
        //                        .Count(g => !g.tickets.Any()),
        //                    AvailableEconomySeats = _context.Seats
        //                        .Where(se => se.AircraftId == ac.AircraftId && se.Class == "Economy")
        //                        .GroupJoin(_context.Tickets,
        //                            se => new { se.Id, sc.Id },
        //                            ti => new { ti.SeatId, ti.ScheduleId },
        //                            (se, tickets) => new { se, tickets })
        //                        .Count(g => !g.tickets.Any())
        //                };

        //    return await query.ToListAsync();

        //}
    }
}
