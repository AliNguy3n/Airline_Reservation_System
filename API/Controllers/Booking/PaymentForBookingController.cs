using API.Data;
using API.DTO.FlightBooking;
using API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System;
using API.DTO.Cart;

namespace API.Controllers.Booking
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentForBookingController : ControllerBase
    {
        readonly ARSDBContext ctx;
        private readonly IEmailSender _emailSender;
        public PaymentForBookingController(ARSDBContext ctx, IEmailSender emailSender)
        {
            this.ctx = ctx;
            _emailSender = emailSender;
        }

        [HttpGet]
        [Route("Payment/{ticketNumber}")]
        public async Task<IActionResult> GetPaymentTicket(string ticketNumber)
        {
            var unitPrice = await ctx.UnitPrices.FirstOrDefaultAsync();
            if (unitPrice == null)
                return NotFound("Unit price data not found.");

            var ticketInfo = await ctx.Tickets
                .Include(t => t.Schedule)
                .ThenInclude(s => s.Flight)
                .Include(t => t.Seat)
                .SingleOrDefaultAsync(t => t.TicketNumber == ticketNumber);

            if (ticketInfo == null)
                return NotFound($"No ticket found with number: {ticketNumber}");

            var distance = ticketInfo.Schedule?.Flight?.Distance ?? 0;
            var seatClass = ticketInfo.Seat?.Class;

            if (distance == 0 || string.IsNullOrEmpty(seatClass))
                return BadRequest("Invalid flight or seat information.");

            var classRate = seatClass switch
            {
                "Business" => unitPrice.BusinessRate,
                "Premium" => unitPrice.PremiumRate,
                _ => unitPrice.EconomyRate
            };

            if (!int.TryParse(ticketInfo.Baggage, out var baggageCount))
                baggageCount = 0;

            var mealPrice = ticketInfo.Meal switch
            {
                "Premium meal" => unitPrice.PremiumMealRate,
                "Business meal" => unitPrice.BusinessMealRate,
                _ => unitPrice.EconomyMealRate
            };

            var total = distance * classRate + baggageCount * unitPrice.BaggageRate + mealPrice;

            return Ok(total);
        }

        [HttpGet]
        [Route("get-ticketid/{ticketnumber}")]
        public async Task<IActionResult> GetTicketId(string ticketnumber)
        {
            Console.WriteLine($"Received TicketNumber: {ticketnumber}");
            var ticket = await ctx.Tickets.Where(t => t.TicketNumber ==  ticketnumber).ToListAsync();
            return Ok(ticket);
        }

        // Create Transaction and Update Ticket
        [HttpPut]
        [Route("transcation-ticket/{email}/{ticketnumber}/{totalprice}/{captureid}")]
        public async Task<IActionResult> Transcation(decimal totalprice,
                                                    string captureid,
                                                    string ticketnumber,
                                                    string email)
        {
            var tickets = await ctx.Tickets
                           .Where(t => t.TicketNumber == ticketnumber)
                           .ToListAsync();
            var account = await ctx.Accounts
                .Include(a => a.Passenger)
                .FirstOrDefaultAsync(p => p.Email == email);
            if (tickets.Count == 0)
            {
                return NotFound("No tickets found with the given ticket number.");
            }
            decimal pricePerTicket = Math.Round(totalprice / tickets.Count, 2);
            string allTicketInfo = "";
            foreach (var item in tickets)
            {
                var existingTransaction = await ctx.Transactions
                                            .FirstOrDefaultAsync(t => t.TicketId == item.TicketId);

                if (existingTransaction == null)
                {
                    var transaction = new Transaction
                    {
                        TicketId = item.TicketId,
                        Total = (float)pricePerTicket,
                        PaymentMethod = "Paypal",
                        CaptureId = captureid,
                    };
                    ctx.Transactions.Add(transaction);
                }

                // Lưu thông tin của vé vào cơ sở dữ liệu sau mỗi lần thêm transaction
                var result = await ctx.SaveChangesAsync();

                if (result > 0)
                {
                    var ticket = await ctx.Tickets
                                        .Include(t => t.Passenger)
                                        .Include(t => t.Schedule)
                                            .ThenInclude(s => s.Flight)
                                                .ThenInclude(f => f.DepartureAirport)
                                        .Include(t => t.Schedule)
                                            .ThenInclude(s => s.Flight)
                                                .ThenInclude(f => f.ArrivalAirport)
                                         .Include(t => t.Seat)
                                        .SingleOrDefaultAsync(t => t.TicketId == item.TicketId);

                    if (ticket != null)
                    {
                        ticket.PaymentStatus = "Paid";
                        ticket.PaymentTime = DateTime.Now;
                        ctx.Entry(ticket).State = EntityState.Modified;

                        // SKyMiles
                        var flight = ticket.Schedule.Flight;
                        var distance = flight.Distance;

                        account.Passenger.SkyMiles += distance;
                        ctx.Entry(account.Passenger).State = EntityState.Modified;

                        // Thêm thông tin từng ticket vào biến allTicketInfo
                        var boardingDateTime = DateTime.Today.Add(ticket.Schedule.BoadingTime.ToTimeSpan());
                        var arrivalTime = boardingDateTime + ticket.Schedule.Flight.EstimatedTime;
                        var newArrivalTime = TimeOnly.FromDateTime(arrivalTime);
                        var estimatedTimeFormatted = $"{ticket.Schedule.Flight.EstimatedTime.Hours}h {ticket.Schedule.Flight.EstimatedTime.Minutes}m";

                        var boardingtime = ticket.Schedule.BoadingTime.ToString("HH:mm");
                        var arrivalTimeNew = newArrivalTime.ToString("HH:mm");

                        var flightDate = ticket.Schedule.FDate.ToDateTime(TimeOnly.MinValue);
                        var formattedDate = flightDate.ToString("dddd, MMM dd'th', yyyy");
                        var formattedDay = flightDate.ToString("dddd");

                        // Thêm thông tin của ticket vào allTicketInfo
                        allTicketInfo += $@"
    <div style=""border: 1px solid #BCCCDC; padding: 20px; max-width: 600px; margin: 0 auto; margin-bottom: 15px; font-family: Arial, sans-serif;"">
        <div>
            <div style=""display: flex; justify-content: space-between; align-items: center;"">
                <div style=""font-size: 16px; font-weight: bold; margin-right: 120px;"">FLIGHT</div>
                <div style=""font-weight: 800;"">
                    {ticket.Schedule.Flight.DepartureAirport.City} - {ticket.Schedule.Flight.ArrivalAirport.City}
                </div>
            </div>
            <hr />
            <div style=""display: flex; justify-content: space-between; gap: 20px;"">
                <div style=""flex: 1;"">
                    <span>Name: <span style=""font-weight: 800; font-size: 16px;"">{ticket.Passenger.FirstName} {ticket.Passenger.LastName}</span></span>
                    <div style=""margin-top: 10px;"">
                        <span>Ticket Number:</span>
                        <span style=""color: #4CC9FE; font-weight: 600; font-size: 20px;"">{ticket.TicketNumber}</span>
                    </div>
                    <div style=""margin-top: 10px;"">
                        <span>Gate: <span style=""font-weight: 800;"">{ticket?.Schedule.Gate}</span></span><br />
                        <span>Class: <span style=""font-weight: 800;"">{ticket.Seat.Class}</span></span><br />
                        <span>Seat: <span style=""font-weight: 800;"">{ticket.Seat.SColumns}{ticket?.Seat.SRows}</span></span>
                    </div>
                </div>
                <div style=""flex: 1;"">
                    <h4 style=""margin: 0;"">{formattedDate}</h4>
                    <p style=""margin: 5px 0;"">{boardingtime} - {arrivalTimeNew} ({estimatedTimeFormatted}, {ticket.TripType})</p>
                    <div style=""display: flex; flex-direction: column; justify-content: space-between; gap: 30px; margin-top: 10px;"">
                        <div style=""display: flex; flex-direction: column; gap: 20px;"">
                            <p style=""font-weight: bold;"">{boardingtime}<br /><span style=""font-weight: normal; color:#9AA6B2;"">{formattedDay}</span></p>
                            <p style=""font-weight: bold;"">{arrivalTimeNew}<br /><span style=""font-weight: normal; color:#9AA6B2;"">{formattedDay}</span></p>
                        </div>

                        <div style=""display: flex; flex-direction: column; gap: 10px;"">
                            <div>
                                <p style=""font-weight: bold; margin: 0;"">{ticket.Schedule.Flight.DepartureAirport.City} ({ticket.Schedule.Flight.DepartureAirport.AirportCode})</p>
                                <span style=""font-weight: normal; color:#9AA6B2;"">{ticket.Schedule.Flight.DepartureAirport.Name}</span>
                            </div>
                            <div>
                                <p style=""font-weight: bold; margin: 0;"">{ticket.Schedule.Flight.ArrivalAirport.City} ({ticket.Schedule.Flight.ArrivalAirport.AirportCode})</p>
                                <span style=""font-weight: normal; color:#9AA6B2;"">{ticket.Schedule.Flight.ArrivalAirport.Name}</span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>";
                    }

                    await ctx.SaveChangesAsync();
                }
            }
            var subject = "Electronic Invoice from ARS";
            try
            {
                await _emailSender.SendEmailAsync(email, subject, allTicketInfo);
            }
            catch (Exception ex)
            {
                return BadRequest($"Payment failed: {ex.Message}");
            }

            return Ok(new
            {
                message = "Payment successful!"
            });
        }


        // Refund
        [HttpGet]
        [Route("get-transaction/{ticketid}")]
        public async Task<ActionResult<Transaction?>> GetTransaction(int ticketid)
        {
            var response = await ctx.Transactions
                .Where(t => t.TicketId == ticketid)
                .Include(t => t.Ticket)
                .SingleOrDefaultAsync();
            return response;
        }

        [HttpPut]
        [Route("refund-ticket/{ticketid}/{email}/{refundAmount}/{total}")]
        public async Task<ActionResult> Refund(int ticketid, string email, decimal refundAmount, float total)
        {
            var ticket = await ctx.Tickets
                .Include(t => t.Passenger)
                .Include(t => t.Schedule)
                    .ThenInclude(s => s.Flight)
                        .ThenInclude(f => f.DepartureAirport)
                .Include(t => t.Schedule)
                    .ThenInclude(s => s.Flight)
                        .ThenInclude(f => f.ArrivalAirport)
                .SingleOrDefaultAsync(t => t.TicketId == ticketid);

            var account = await ctx.Accounts
               .Include(a => a.Passenger)
               .FirstOrDefaultAsync(p => p.Email == email);
            if (ticket != null)
            {
                var transcation = await ctx.Transactions.SingleOrDefaultAsync(trans => trans.TicketId == ticket.TicketId);
                ticket.PaymentStatus = "Refund";
                transcation.Total = total;
                if (transcation != null)
                {
                    var distance = ticket.Schedule.Flight.Distance;

                    account.Passenger.SkyMiles -= distance;
                    ctx.Entry(account.Passenger).State = EntityState.Modified;
                    ctx.Entry(ticket).State = EntityState.Modified;
                    ctx.Entry(transcation).State = EntityState.Modified;
                    var subject = $"Refund Approved – Ticket #{ticket.TicketNumber}";
                    var body = $"Dear,<strong> {ticket.Passenger.FirstName}</strong><br>\r\n" +
                        "Refund Processed Successfully!<br>\r\n            " +
                        $"Ticket Number: <strong>{ticket.TicketNumber}</strong><br>\r\n" +
                        $"From: <strong>{ticket.Schedule.Flight.DepartureAirport.City}</strong> - To: <strong>{ticket.Schedule.Flight.ArrivalAirport.City}</strong><br>\r\n" +
                        $"Refund Amount: <span class=\"amount\">${refundAmount}</span><br>\r\n" +
                        $"Refund Date: <strong>{DateTime.Now}</strong><br>\r\n    " +
                        "The refund has been successfully";
                    try
                    {
                        await _emailSender.SendEmailAsync(email, subject, body);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        return BadRequest($"Registration successful, but failed to send verification email: {ex.Message}");
                    }
                    await ctx.SaveChangesAsync();
                    return Ok("Updated Sucessfully");
                }


            }
            return NotFound();
        }


    }
}
