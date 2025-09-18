using API.Data;
using API.DTO.Admin;
using API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace API.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ARSDBContext ctx;
        readonly IWebHostEnvironment env;
        public AdminController(ARSDBContext ctx, IWebHostEnvironment env) { 
            this.ctx = ctx;
            this.env = env;
        }

        // ---------------------------------------------------- Ticket ------------------------------------------

        [HttpGet]
        [Route("tickets")]
        public async Task<ActionResult<List<Ticket?>>> GetTickets()
        {
            return Ok(await ctx.Tickets.ToListAsync());
        }

        // ---------------------------------------------------- Seats ------------------------------------------
        [HttpGet]
        [Route("seats")]
        public async Task<ActionResult<List<Seat?>>> GetSeats()
        {
            return Ok(await ctx.Seats.ToListAsync());
        }
        [HttpGet]
        [Route("seats/{id}")]
        public async Task<ActionResult<Seat?>> GetSeat(int id)
        {
            var existingSeat = await ctx.Seats.SingleOrDefaultAsync(a => a.SeatId == id);
            if (existingSeat == null)
            {
                return NotFound("Seat is unavailable");
            }
            return Ok(existingSeat);
        }

        [HttpPost]
        [Route("seats/create/{aircraftId}")]
        public async Task<ActionResult> PostSeat(int aircraftId)
        {
            var seatColumns = new Dictionary<string, (int numberOfSeats, string[] columns)>
    {
        { "Business", (16, new string[] { "A", "C", "D", "F"}) },
        { "Premium", (36, new string[] { "A", "B", "C", "D", "E", "F" }) },
        { "Economy", (109, new string[] { "A", "B", "C", "D", "E", "F" }) }
    };

            var seats = new List<Seat>();
            int seatNumber = 1;  // Tổng số ghế đã tạo
            int totalSeats = seatColumns.Sum(sc => sc.Value.numberOfSeats);
            Console.WriteLine($"Total Seat: {totalSeats}");
            int row = 1;  // Row sẽ không reset nữa

            // Duyệt qua từng loại ghế và tạo ghế cho từng loại
            foreach (var seatClass in seatColumns)
            {
                var classDetails = seatClass.Value;
                int totalColumns = classDetails.columns.Length;
                int rows = (int)Math.Ceiling((double)classDetails.numberOfSeats / totalColumns);

                // Tạo ghế cho từng dòng và cột
                for (int r = 0; r < rows; r++) // Duyệt qua các hàng
                {
                    foreach (var column in classDetails.columns) // Duyệt qua các cột
                    {
                        // Kiểm tra lại nếu đã tạo đủ số ghế của loại này
                        if (seatNumber >= totalSeats) break;

                        var seat = new Seat
                        {
                            AircraftId = aircraftId, // Sử dụng aircraftId truyền vào
                            Class = seatClass.Key,   // Sử dụng tên loại ghế (Business, Premium, Economy)
                            SRows = row,             // Row không reset mà sẽ tiếp tục từ giá trị trước đó
                            SColumns = column
                        };

                        seats.Add(seat);
                        seatNumber++;
                    }

                    // Tăng row sau mỗi lần tạo ghế cho tất cả các cột
                    row++;

                    // Kiểm tra nếu đã tạo đủ số ghế của loại này, dừng vòng lặp
                    if (seatNumber >= totalSeats) break;
                }

                // Dừng vòng lặp nếu đã tạo đủ số ghế cho tất cả các loại
                if (seatNumber >= totalSeats) break;
            }

            // Thêm tất cả ghế vào cơ sở dữ liệu
            ctx.Seats.AddRange(seats);
            var result = await ctx.SaveChangesAsync();

            if (result > 0)
            {
                return Ok(seats); // Trả về danh sách ghế đã tạo
            }

            return BadRequest("Failed to create seats.");
        }
        [HttpPut]
        [Route("seats/update/{id}")]
        public async Task<ActionResult> PutSeat([FromBody] SeatDTO dto, int id)
        {
            var existingSeat = await ctx.Seats.SingleOrDefaultAsync(a => a.SeatId == id);
            if (existingSeat == null)
            {
                return NotFound("Airport not found");
            }
            existingSeat.AircraftId = dto.AircraftId;
            existingSeat.Class = dto.Class;
            existingSeat.SRows = dto.SRows;
            existingSeat.SColumns = dto.SColumns;

            ctx.Entry(existingSeat).State = EntityState.Modified;
            var result = await ctx.SaveChangesAsync();
            if (result > 0)
            {
                return Ok("Updated Successfully");
            }
            return BadRequest();
        }

        [HttpDelete]
        [Route("seats/delete/{id}")]
        public async Task<ActionResult> DeleteSeat(int id)
        {
            var existingSeat = await ctx.Seats.SingleOrDefaultAsync(a => a.SeatId == id);
            if (existingSeat == null)
            {
                return NotFound("Airport not found");
            }
            else
            {
                ctx.Seats.Remove(existingSeat);
                await ctx.SaveChangesAsync();
            }

            return Ok("Deleted Successfully");
        }


        // ---------------------------------------------------- Airport ------------------------------------------
        [HttpGet]
        [Route("airport")]
        public async Task<ActionResult<List<Airport?>>> GetAirports()
        {
            return Ok(await ctx.Airports.ToListAsync());
        }
        [HttpGet]
        [Route("airport/{id}")]
        public async Task<ActionResult<Airport?>> GetAirport(int id)
        {
            var existingAirport = await ctx.Airports.SingleOrDefaultAsync(a => a.AirportId == id);
            if (existingAirport == null)
            {
                return NotFound("Airport is unavailable");
            }
            return Ok(existingAirport);
        }

        [HttpGet]
        [Route("airport/city/{id}")]
        public async Task<ActionResult<Airport?>> GetAirportCity(int id)
        {
            var existingAirport = await ctx.Airports.SingleOrDefaultAsync(a => a.AirportId == id);
            if (existingAirport == null)
            {
                return NotFound("Airport is unavailable");
            }
            return Ok(new { City = existingAirport.City , AirportCode = existingAirport.AirportCode, Id = existingAirport.AirportId});
        }

        [HttpPost]
        [Route("airport/create")]
        public async Task<ActionResult> PostAirport([FromBody] AirportDTO dto)
        {
            var airport = new Airport
            {
                AirportCode = dto.AirportCode,
                Name = dto.Name,
                City = dto.City,
                Country = dto.Country,
                Timezone = dto.Timezone
            };
            ctx.Airports.Add(airport);
            var result = await ctx.SaveChangesAsync();
    
            if(result > 0)
            {
                return Ok(airport);
            }
            return BadRequest();
        }
        [HttpPut]
        [Route("airport/update/{id}")]
        public async Task<ActionResult> PutAirport([FromBody] AirportDTO dto, int id)
        {
            var existingAirport = await ctx.Airports.SingleOrDefaultAsync(a => a.AirportId == id);
            if(existingAirport == null)
            {
                return NotFound("Airport not found");
            }
            existingAirport.AirportCode = dto.AirportCode;
            existingAirport.Name = dto.Name;
            existingAirport.City = dto.City;
            existingAirport.Country = dto.Country;
            existingAirport.Timezone = dto.Timezone;

            ctx.Entry(existingAirport).State = EntityState.Modified;
            var result = await ctx.SaveChangesAsync();
            if(result > 0)
            {
                return Ok("Updated Successfully");
            }
            return BadRequest();
        }

        [HttpDelete]
        [Route("airport/delete/{id}")]
        public async Task<ActionResult> DeleteAirport(int id)
        {
            var existingAirport = await ctx.Airports.SingleOrDefaultAsync(a => a.AirportId == id);
            if (existingAirport == null)
            {
                return NotFound("Airport not found");
            }
            else
            {
                ctx.Airports.Remove(existingAirport);
                await ctx.SaveChangesAsync();
            }

            return Ok("Deleted Successfully");
        }

        //  -------------------------------------------- Flight ------------------------------------------------
        [HttpGet]
        [Route("flight")]
        public async Task<ActionResult<List<Flight?>>> GetFlights()
        {
            return Ok(await ctx.Flights.ToListAsync());
        }

        [HttpGet]
        [Route("flight/{id}")]
        public async Task<ActionResult<Flight?>> GetFlight(int id)
        {
            var existingFlight = await ctx.Flights.SingleOrDefaultAsync(a => a.FlightId == id);
            if (existingFlight == null)
            {
                return NotFound("Flight is unavailable");
            }
            return Ok(existingFlight);
        }

        [HttpPost]
        [Route("flight/create")]
        public async Task<ActionResult> PostFlight([FromBody] FlightDTO dto)
        {
            var flight = new Flight
            {
                FlightCode = dto.FlightCode,
                DepartureAirportId = dto.DepartureAirportId,
                ArrivalAirportId = dto.ArrivalAirportId,
                EstimatedTime = dto.EstimatedTime,
                Distance = dto.Distance
            };
            ctx.Flights.Add(flight);
            var result = await ctx.SaveChangesAsync();

            if (result > 0)
            {
                return Ok(flight);
            }
            return BadRequest();
        }
        [HttpPut]
        [Route("flight/update/{id}")]
        public async Task<ActionResult> PutFlight([FromBody] FlightDTO dto, int id)
        {
            var existingFlight = await ctx.Flights.SingleOrDefaultAsync(a => a.FlightId == id);
            if (existingFlight == null)
            {
                return NotFound("Flight not found");
            }
            existingFlight.FlightCode = dto.FlightCode;
            existingFlight.DepartureAirportId = dto.DepartureAirportId;
            existingFlight.ArrivalAirportId = dto.ArrivalAirportId;
            existingFlight.EstimatedTime = dto.EstimatedTime;
            existingFlight.Distance = dto.Distance;

            ctx.Entry(existingFlight).State = EntityState.Modified;
            var result = await ctx.SaveChangesAsync();
            if (result > 0)
            {
                return Ok("Updated Successfully");
            }
            return BadRequest();
        }

        [HttpDelete]
        [Route("flight/delete/{id}")]
        public async Task<ActionResult> DeleteFlight(int id)
        {
            var existingFlight = await ctx.Flights.SingleOrDefaultAsync(a => a.FlightId == id);
            if (existingFlight == null)
            {
                return NotFound("Flight not found");
            }
            ctx.Flights.Remove(existingFlight);
            var result = await ctx.SaveChangesAsync();
            if (result > 0)
            {
                return Ok("Deleted Successfully");

            }
            return BadRequest();
        }


        // ----------------------------------------- Schedule -----------------------------------------------
        [HttpGet]
        [Route("schedule")]
        public async Task<ActionResult<List<Schedule?>>> GetSchedules()
        {
            return Ok(await ctx.Schedules.ToListAsync());
        }

        [HttpGet]
        [Route("schedule/{id}")]
        public async Task<ActionResult<Schedule?>> GetSchedule(int id)
        {
            var existingSchedule = await ctx.Schedules.SingleOrDefaultAsync(a => a.ScheduleId == id);
            if (existingSchedule == null)
            {
                return NotFound("Schedule is unavailable");
            }
            return Ok(existingSchedule);
        }

        [HttpPost]
        [Route("schedule/create")]
        public async Task<ActionResult> PostSchedule([FromBody] ScheduleDTO dto)
        {
            TimeOnly startTime = dto.BoadingTime; 
            TimeOnly endTime = new TimeOnly(22, 0, 0); 
            TimeOnly resetTime = new TimeOnly(7, 0, 0); 

            // Lấy danh sách FlightId và AircraftId từ database
            var flightIds = await ctx.Flights
                          .OrderBy(f => f.FlightId)  
                          .Select(f => f.FlightId)
                          .ToListAsync();
            Console.WriteLine($"Flight IDs: {string.Join(", ", flightIds)}");
            var aircraftIds = await ctx.Aircrafts.Select(a => a.AircraftId).ToListAsync();

            int scheduleCount = 0;
            int currentFlightIndex = flightIds.IndexOf(dto.FlightId);
            int currentAircraftIndex = 0;
            TimeOnly currentTime = startTime;

            if (flightIds.Count == 0 || aircraftIds.Count == 0)
            {
                return BadRequest("FlightId or AircraftId list is empty.");
            }
            while (true)
            {
                var schedule = new Schedule
                {
                    FlightId = flightIds[currentFlightIndex],
                    FDate = dto.FDate,
                    BoadingTime = currentTime,
                    Gate = dto.Gate,
                    AircraftId = aircraftIds[currentAircraftIndex],
                    Status = dto.Status
                };

                ctx.Schedules.Add(schedule);
                scheduleCount++;

                currentTime = currentTime.AddMinutes(30); 

                if (currentTime > endTime)
                {
                    currentTime = resetTime; 
                }

                currentAircraftIndex++;
                if (currentAircraftIndex >= aircraftIds.Count)
                {
                    currentAircraftIndex = 0;
                }

                currentFlightIndex++;
                Console.WriteLine($"Current Flight Index: {currentFlightIndex}");
                if (currentFlightIndex >= flightIds.Count)
                {
                    break;
                }
            }

            var result = await ctx.SaveChangesAsync();

            if (result > 0)
            {
                return Ok(new { Message = "Schedules generated successfully", TotalSchedules = scheduleCount });
            }
            return BadRequest("Failed to generate schedules.");
        }
        [HttpPut]
        [Route("schedule/update/{id}")]
        public async Task<ActionResult> PutSchedule([FromBody] ScheduleDTO dto, int id)
        {
            var existingSchedule = await ctx.Schedules.SingleOrDefaultAsync(a => a.ScheduleId == id);
            if (existingSchedule == null)
            {
                return NotFound("Airport not found");
            }
            existingSchedule.FlightId = dto.FlightId;
            existingSchedule.FDate = dto.FDate;
            existingSchedule.BoadingTime = dto.BoadingTime;
            existingSchedule.Gate = dto.Gate;
            existingSchedule.AircraftId = dto.AircraftId;
            existingSchedule.Status = dto.Status;

            ctx.Entry(existingSchedule).State = EntityState.Modified;
            var result = await ctx.SaveChangesAsync();
            if (result > 0)
            {
                return Ok("Updated Successfully");
            }
            return BadRequest();
        }

        [HttpDelete]
        [Route("schedule/delete/{id}")]
        public async Task<ActionResult> DeleteSchedule(int id)
        {
            var existingSchedule = await ctx.Schedules.SingleOrDefaultAsync(a => a.ScheduleId == id);
            if (existingSchedule == null)
            {
                return NotFound("Schedule not found");
            }
            ctx.Schedules.Remove(existingSchedule);
            var result = await ctx.SaveChangesAsync();
            if (result > 0)
            {
                return Ok("Deleted Successfully");

            }
            return BadRequest();
        }

        // --------------------------------------------------- Aircraft -------------------------------------
        [HttpGet]
        [Route("aircraft")]
        public async Task<ActionResult<List<Aircraft?>>> GetAircrafts()
        {
            return Ok(await ctx.Aircrafts.ToListAsync());
        }


        [HttpGet]
        [Route("aircraft/{id}")]
        public async Task<ActionResult<Aircraft?>> GetAircraft(int id)
        {
            var existingAircraft = await ctx.Aircrafts.SingleOrDefaultAsync(a => a.AircraftId == id);
            if (existingAircraft == null)
            {
                return NotFound("Aircraft is unavailable");
            }
            return Ok(existingAircraft);
        }

        [HttpPost]
        [Route("aircraft/create")]
        public async Task<ActionResult> PostAircraft([FromBody] AircraftDTO dto)
        {
            var aircraft = new Aircraft
            {
                AircraftId = dto.AircraftId,
                AircraftCode = dto.AircraftCode,
                AircraftGeneric = dto.AircraftGeneric
            };
            ctx.Aircrafts.Add(aircraft);
            var result = await ctx.SaveChangesAsync();

            if (result > 0)
            {
                return Ok(aircraft);
            }
            return BadRequest();
        }
        [HttpPut]
        [Route("aircraft/update/{id}")]
        public async Task<ActionResult> PutAircraft([FromBody] AircraftDTO dto, int id)
        {
            var existingAircraft = await ctx.Aircrafts.SingleOrDefaultAsync(a => a.AircraftId == id);
            if (existingAircraft == null)
            {
                return NotFound("Airport not found");
            }
            existingAircraft.AircraftCode = dto.AircraftCode;
            existingAircraft.AircraftGeneric = dto.AircraftGeneric;

            ctx.Entry(existingAircraft).State = EntityState.Modified;
            var result = await ctx.SaveChangesAsync();
            if (result > 0)
            {
                return Ok("Updated Successfully");
            }
            return BadRequest();
        }

        [HttpDelete]
        [Route("aircraft/delete/{id}")]
        public async Task<ActionResult> DeleteAircraft(int id)
        {
            var existingAircraft = await ctx.Aircrafts.SingleOrDefaultAsync(a => a.AircraftId == id);
            if (existingAircraft == null)
            {
                return NotFound("Aircraft not found");
            }
            ctx.Aircrafts.Remove(existingAircraft);
            var result = await ctx.SaveChangesAsync();
            if (result > 0)
            {
                return Ok("Deleted Successfully");

            }
            return BadRequest();
        }


        //[HttpGet]
        //[Route("Upload/{img}")]
        //public async Task<ActionResult> GetImage(string img)
        //{
        //    const string UPLOAD_FOLDER = "Upload";
        //    var imgPath = Path.Combine(env.ContentRootPath, UPLOAD_FOLDER, img);
        //    if (System.IO.File.Exists(imgPath))
        //    {
        //        var imgBytes = await System.IO.File.ReadAllBytesAsync(imgPath);
        //        new FileExtensionContentTypeProvider().TryGetContentType(Path.GetFileName(imgPath), out var contentType);
        //        return File(imgBytes, contentType ?? "application/octet-stream");
        //    }
        //    return NotFound();
        //}

        // ---------------------------------------------------- Passenger ------------------------------------------
        [HttpGet]
        [Route("passenger")]
        public async Task<ActionResult<List<Ticket>>?> Passenger()
        {
            var tickets = await ctx.Tickets
       .Include(t => t.Passenger)
       .Select(t => new
       {
           TicketNumber = t.TicketNumber,
           Status = t.Status,
           TicketTime = t.TicketTime,
           PaymentStatus = t.PaymentStatus,
           PaymentTime = t.PaymentTime,
           Passenger = t.Passenger
       })
       .ToListAsync();
            return Ok(tickets);
        }

        [HttpGet]
        [Route("transaction")]
        public async Task<ActionResult<List<Transaction>>> Transaction()
        {
            var transaction = await ctx.Transactions
                .Include(t => t.Ticket)
                .ToListAsync();
            return Ok(transaction);
        }
    }
}
