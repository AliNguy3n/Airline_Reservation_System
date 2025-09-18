using CLIENT.DTO.Admin;
using CLIENT.Models;
using CLIENT.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CLIENT.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        readonly IAirportService airportservice;
        readonly IFlightService flightservice;
        readonly IAircraftService aircraftservice;
        readonly IScheduleService scheduleservice;
        readonly ITicketService ticketservice;
        readonly ISeatsService seatsService;

        public AdminController(IAirportService airportservice, IFlightService flightservice, IAircraftService aircraftservice, IScheduleService scheduleservice, ITicketService ticketservice, ISeatsService seatsService)
        {
            this.airportservice = airportservice;
            this.flightservice = flightservice;
            this.aircraftservice = aircraftservice;
            this.scheduleservice = scheduleservice;
            this.ticketservice = ticketservice;
            this.seatsService = seatsService;
        }

        public IActionResult Index()
        {
            return View();
        }


        //  -------------------------------------------- Ticket ------------------------------------------------
        public async Task<IActionResult> Ticket()
        {
            var response = await ticketservice.GetTickets();
            if (response == null)
            {
                return BadRequest("Not Found Tickets");
            }
            return PartialView("Ticket", response);
        }

        //  -------------------------------------------- Seats ------------------------------------------------
        public async Task<IActionResult> Seats()
        {
            var response = await seatsService.GetSeats();
            return PartialView("Seats", response);
        }

        public async Task<IActionResult> PostSeat()
        {
            var aircraft = await aircraftservice.GetAircrafts();
            if (aircraft == null || !aircraft.Any())
            {
                ViewBag.Aircraft = new List<SelectListItem>
                {
                    new SelectListItem{ Value = "", Text = "No Aircraft Available"}
                };

            }
            else
            {
                ViewBag.Aircraft = aircraft.Select(a => new SelectListItem
                {
                    Value = a.AircraftId.ToString(),
                    Text = $"{a.AircraftGeneric}"
                }).ToList();

            }
            return PartialView("PostSeat");
        }
        [HttpPost]
        public async Task<IActionResult> PostSeat(int aircraftId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Cannot create seat! All fields are required and cannot be left empty.");
            }
            var response = await seatsService.PostSeat(aircraftId);
            if (response != null)
            {
                return RedirectToAction("Seats", "Admin");
            }
            return BadRequest("Cannot create seat. Please try again.");
        }
        public async Task<IActionResult> UpdateSeat(int id)
        {
            var response = await seatsService.GetSeat(id);
            var aircraft = await aircraftservice.GetAircrafts();
            if (aircraft == null || !aircraft.Any())
            {
                ViewBag.Aircraft = new List<SelectListItem>
                {
                    new SelectListItem{ Value = "", Text = "No Aircraft Available"}
                };

            }
            else
            {
                ViewBag.Aircraft = aircraft.Select(a => new SelectListItem
                {
                    Value = a.AircraftId.ToString(),
                    Text = $"{a.AircraftGeneric}"
                }).ToList();

            }
            if (response != null)
            {
                SeatDTO seat = new SeatDTO
                {
                    AircraftId = response.AircraftId,
                    Class = response.Class,
                    SRows = response.SRows,
                    SColumns = response.SColumns
                };
                return PartialView("UpdateSeat", seat);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSeat(SeatDTO dto, int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Cannot Update! All fields are required and cannot be left empty.");
            }

            var repsonse = await seatsService.PutSeat(dto, id);
            Console.WriteLine($"Response: {repsonse}");
            if (repsonse != null)
            {
                return RedirectToAction("Seats", "Admin");
            }
            return BadRequest("Cannot Update! Please try again.");
        }


        public async Task<IActionResult> DeleteSeat(int id)
        {
            var response = await seatsService.DeleteSeat(id);
            if (response != null)
            {
                return Json(new { success = true, message = "Seat deleted successfully." });
            }
            return Json(new { success = false, message = "Failed to delete seat." });
        }


        //  -------------------------------------------- Passgener ------------------------------------------------
        public async Task<IActionResult> Passenger()
        {
            var response = await flightservice.GetPassengers();
            if(response == null)
            {
                return BadRequest("Not Found Passenger");
            }
            return PartialView("Passenger",response);
        }


        public async Task<IActionResult> Transaction()
        {
            var response = await flightservice.GetTransactions();
            if (response == null)
            {
                return BadRequest("Not Found Transcation");
            }
            return PartialView("Transaction", response);
        }

        //  -------------------------------------------- Flight ------------------------------------------------
        public async Task<IActionResult> Flight()
        {
            var response = await flightservice.GetFlights();
            return PartialView("Flight",response);
        }

        public async Task<IActionResult> PostFlight()
        {
            var airport = await airportservice.GetAirports();
            if(airport == null || !airport.Any())
            {
                ViewBag.Airport = new List<SelectListItem>
                {
                    new SelectListItem{ Value = "", Text = "No Airport Available"}
                };

            }
            else
            {
                ViewBag.Airport = airport.Select(a => new SelectListItem
                {
                    Value = a.AirportId.ToString(),
                    Text = $"{a.AirportId} - {a.Name}"
                }).ToList();

            }
            return PartialView("PostFlight");
        }
        [HttpPost]
        public async Task<IActionResult> PostFlight(FlightDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Cannot create flight! All fields are required and cannot be left empty.");
            }
            var response = await flightservice.PostFlight(dto);
            if (response != null)
            {
                return RedirectToAction("Flight","Admin");
            }
            return BadRequest("Cannot create flight. Please try again.");
        }
        public async Task<IActionResult> UpdateFlight(int id)
        {
            var response = await flightservice.GetFlight(id);
            var airport = await airportservice.GetAirports();
            if (airport == null || !airport.Any())
            {
                ViewBag.Airport = new List<SelectListItem>
                {
                    new SelectListItem{ Value = "", Text = "No Airport Available"}
                };

            }
            else
            {
                ViewBag.Airport = airport.Select(a => new SelectListItem
                {
                    Value = a.AirportId.ToString(),
                    Text = $"{a.AirportId} - {a.Name}"
                }).ToList();

            }

            if (response != null)
            {
                FlightDTO flight = new FlightDTO
                {
                    FlightCode = response.FlightCode,
                    DepartureAirportId = response.DepartureAirportId,
                    ArrivalAirportId = response.ArrivalAirportId,
                    EstimatedTime = response.EstimatedTime,
                    Distance = response.Distance
                };
                return PartialView("UpdateFlight", flight);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateFlight(FlightDTO dto, int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Cannot Update! All fields are required and cannot be left empty.");
            }

            var repsonse = await flightservice.PutFlight(dto, id);
            Console.WriteLine($"Response: {repsonse}");
            if (repsonse != null)
            {
                return RedirectToAction("Flight", "Admin");
            }
            return BadRequest("Cannot Update! Please try again.");
        }


        public async Task<IActionResult> DeleteFlight(int id)
        {
            var response = await flightservice.DeleteFlight(id);
            if (response != null)
            {
                return Json(new { success = true, message = "Flight deleted successfully." });
            }
            return Json(new { success = false, message = "Failed to delete flight." });
        }


        // ----------------------------------------- Schedule -----------------------------------------------
        public async Task<IActionResult> Schedule()
        {
            var response = await scheduleservice.GetSchedules();
            return PartialView("Schedule",response);
        }
        public async Task<IActionResult> PostSchedule()
        {
            var flights = await flightservice.GetFlights();
            var aircraft = await aircraftservice.GetAircrafts();
            if(flights == null || !flights.Any() || aircraft == null || !aircraft.Any())
            {
                ViewBag.Flight = new List<SelectListItem>
                {
                    new SelectListItem{ Value = "", Text = "No Flight Available"}
                };

                ViewBag.Aircraft = new List<SelectListItem>
                {
                    new SelectListItem{ Value = "", Text = "No Aircraft Available"}
                };
            }
            else
            {
                ViewBag.Flight = flights.Select(f => new SelectListItem
                {
                    Value = f.FlightId.ToString(),
                    Text = $"{f.FlightId} - {f.FlightCode}"
                }).ToList();

                ViewBag.Aircraft = aircraft.Select(a => new SelectListItem
                {
                    Value = a.AircraftId.ToString(),
                    Text = $"{a.AircraftId} - {a.AircraftGeneric}"
                }).ToList();
            }
            return PartialView("PostSchedule");
        }

        [HttpPost]
        public async Task<IActionResult> PostSchedule(ScheduleDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Cannot create schedule! All fields are required and cannot be left empty.");
            }
            var response = await scheduleservice.PostSchedule(dto);
            if (response != null)
            {
                return RedirectToAction("Schedule", "Admin");
            }
            return BadRequest("Cannot create schedule. Please try again.");
        }

        public async Task<IActionResult> UpdateSchedule(int id)
        {
            var response = await scheduleservice.GetSchedule(id);
            var flights = await flightservice.GetFlights();
            var aircraft = await aircraftservice.GetAircrafts();
            if (flights == null || !flights.Any())
            {
                ViewBag.Flight = new List<SelectListItem>
                {
                    new SelectListItem{ Value = "", Text = "No Flight Available"}
                };
                ViewBag.Aircraft = new List<SelectListItem>
                {
                    new SelectListItem{ Value = "", Text = "No Aircraft Available"}
                };
            }
            else
            {
                ViewBag.Flight = flights.Select(f => new SelectListItem
                {
                    Value = f.FlightId.ToString(),
                    Text = $"{f.FlightId} - {f.FlightCode}"
                }).ToList();

                ViewBag.Aircraft = aircraft.Select(a => new SelectListItem
                {
                    Value = a.AircraftId.ToString(),
                    Text = $"{a.AircraftId} - {a.AircraftGeneric}"
                }).ToList();
            }
            if (response != null)
            {
                ScheduleDTO schedule = new ScheduleDTO
                {
                    FlightId = response.FlightId,
                    FDate = response.FDate,
                    BoadingTime = response.BoadingTime,
                    Gate = response.Gate,
                    AircraftId = response.AircraftId,
                    Status = response.Status
                };
                return PartialView("UpdateSchedule", schedule);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSchedule(ScheduleDTO dto, int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Cannot Update! All fields are required and cannot be left empty.");
            }

            var repsonse = await scheduleservice.PutSchedule(dto, id);
            Console.WriteLine($"Response: {repsonse}");
            if (repsonse != null)
            {
                return RedirectToAction("Schedule", "Admin");
            }
            return BadRequest("Cannot Update! Please try again.");
        }


        public async Task<IActionResult> DeleteSchedule(int id)
        {
            var response = await scheduleservice.DeleteSchedule(id);
            if (response != null)
            {
                return Json(new { success = true, message = "Schedule deleted successfully." });
            }
            return Json(new { success = false, message = "Failed to delete schedule." });
        }


        // ---------------------------------------------------- Airport ------------------------------------------
        public async Task<IActionResult> Airport()
        {
            var response = await airportservice.GetAirports();
            return PartialView("Airport",response);
        }
        
        public IActionResult PostAirport()
        {
            return PartialView("PostAirport");
        }
        [HttpPost]
        public async Task<IActionResult> PostAirport(AirportDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Cannot create airport! All fields are required and cannot be left empty.");
            }
            var response = await airportservice.PostAirport(dto);
            if(response != null)
            {
                return RedirectToAction("Airport", "Admin");
            }
            return BadRequest("Cannot create airport. Please try again.");
        }

        public async Task<IActionResult> UpdateAirport(int id)
        {
            var response = await airportservice.GetAirport(id);
            if (response != null)
            {
                AirportDTO airport = new AirportDTO
                {
                    AirportCode = response.AirportCode,
                    Name = response.Name,
                    City = response.City,
                    Country = response.Country,
                    Timezone = response.Timezone
                };
                return PartialView("UpdateAirport", airport);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAirport(AirportDTO dto, int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Cannot Update! All fields are required and cannot be left empty.");
            }

            var repsonse = await airportservice.PutAirport(dto, id);
            Console.WriteLine($"Response: {repsonse}");
            if (repsonse != null)
            {
                return RedirectToAction("Airport", "Admin");
            }
            return BadRequest("Cannot Update! Please try again.");
        }


        public async Task<IActionResult> DeleteAirport(int id)
        {
            var response = await airportservice.DeleteAirport(id);
            if (response != null)
            {
                return Json(new { success = true, message = "Airport deleted successfully." });
            }
            return Json(new { success = false, message = "Failed to delete airport." });
        }

        // --------------------------------------------------- Aircraft -------------------------------------
        public async Task<IActionResult> Aircraft()
        {
            var response = await aircraftservice.GetAircrafts();
            return PartialView("Aircraft",response);
        }

        public async Task<IActionResult> PostAircraft()
        {
            return PartialView("PostAircraft");
        }

        [HttpPost]
        public async Task<IActionResult> PostAircraft(AircraftDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Cannot create aircraft! All fields are required and cannot be left empty.");
            }
            var response = await aircraftservice.PostAircraft(dto);

            if (response != null)
            {
                return RedirectToAction("Aircraft", "Admin");
            }
            return BadRequest("Cannot create aircraft. Please try again.");
        }

        public async Task<IActionResult> UpdateAircraft(int id)
        {

      
            var response = await aircraftservice.GetAircraft(id);
            if (response != null)
            {
                AircraftDTO aircraft = new AircraftDTO
                {
                    AircraftCode = response.AircraftCode,
                    AircraftGeneric = response.AircraftGeneric
                };
                return PartialView("UpdateAircraft", aircraft);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAircraft(AircraftDTO dto, int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Cannot Update! All fields are required and cannot be left empty.");
            }

            var repsonse = await aircraftservice.PutAircraft(dto, id);
            Console.WriteLine($"Response: {repsonse}");
            if (repsonse != null)
            {
                return RedirectToAction("Aircraft", "Admin");
            }
            return BadRequest("Cannot Update! Please try again.");
        }


        public async Task<IActionResult> DeleteAircraft(int id)
        {
            var response = await aircraftservice.DeleteAircraft(id);
            if (response != null)
            {
                return Json(new { success = true, message = "Aircraft deleted successfully." });
            }
            return Json(new { success = false, message = "Failed to delete aircraft." });
        }

    }
}
