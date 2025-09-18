using CLIENT.DTO.FlightBooking;
using CLIENT.Models;
using CLIENT.Services;
using CLIENT.Services.FlightBooking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text.Json;

namespace CLIENT.Controllers.FlightBooking
{
    [Authorize(Roles = "User")]
    public class FlightBookingController : Controller
    {
        readonly IFlightBookingService service;
        private readonly PaypalClient _paypalClient;

        public FlightBookingController(IFlightBookingService service, PaypalClient _paypalClient)
        {
            this.service = service;
            this._paypalClient = _paypalClient;
        }


        public async Task<IActionResult> FindFlight(FindFlightRequestDTO request)
        {
<<<<<<< HEAD
            

=======

            Console.WriteLine(request);
>>>>>>> b5b9186 (Done-Latest)
            if (!ModelState.IsValid)
            {
                return View("../AirlineHome/Index");
            }

            var result = await service.FindFlight(
                request.flightType,
                request.passenger,
                request.departure,
                request.arrival,
                request.departureDate,
                request.returnDate ?? request.departureDate
            );
            HttpContext.Session.SetString("FlightType", request.flightType);
            ViewBag.PassengerCounts = request.passenger;
            ViewBag.FlightType = request.flightType;
            ViewBag.Departure = request.departure;
            ViewBag.Arrival = request.arrival;

            return View(result);
        }

        [HttpGet]
        [Route("FlightBooking/GetSeatsStatus/{ScheduleId}")]
        public async Task<string> GetSeatsStatus(int ScheduleId)
        {
            var result = await service.GetSeatsStatus(ScheduleId);

            return result;
        }

        [HttpGet]
        [Route("FlightBooking/GetFlightInfo/{ScheduleId}")]
        public async Task<string> GetFlightInfo(int ScheduleId)
        {
            var result = await service.GetFlightInfo(ScheduleId);
            return result;
        }

        public IActionResult PassengerInfoForFlight(int passengerCounts)
        {
            ViewBag.PassengerCounts = passengerCounts;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> SubmitFlight(BookingViewModel model)
        {
            var flightType = HttpContext.Session.GetString("FlightType");
            if (!string.IsNullOrEmpty(flightType))
            {
                flightType = string.Join("-", flightType
                    .Split('-', ' ')
                    .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower())
                );
            }
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await service.SubmitFlight(model, flightType);
                    Console.WriteLine("Ticket Number: " + result);

                    return RedirectToAction("SusssessBooking", new { ticketNumber = result });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while processing your request.");
                }
            }

            // Nếu có lỗi validation
            var Passengers = model.Passengers ?? new List<PassengerVIewModel>();
            ViewBag.PassengerCounts = Passengers.Count;
            return View("PassengerInfoForFlight", model);
        }

        public async Task<IActionResult> SusssessBooking(string ticketNumber)
        {
            var paymentResult = await service.GetPaymentTicketAsync(ticketNumber);
            TempData["TotalPrice"] = paymentResult;
            Console.WriteLine($"Payment: {paymentResult}");
            HttpContext.Session.SetString("TicketNumber", ticketNumber);
            HttpContext.Session.SetString("TotalPrice", paymentResult.ToString());
            return View(await service.GetTicketsByNumber(ticketNumber));
        }

        public IActionResult FaildBooking()
        {
            return View();
        }

        [HttpGet]
        [Route("Payment/{ticketNumber}")]
        public async Task<IActionResult> GetPaymentTicket(string ticketNumber)
        {
            try
            {
                var paymentAmount = await service.GetPaymentTicketAsync(ticketNumber);

                return Ok(new { TicketNumber = ticketNumber, PaymentAmount = paymentAmount });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Error = ex.Message });
            }
        }

        // Payment
        public IActionResult Checkout()
        {
            ViewBag.ClientId = _paypalClient.ClientId;
            ViewBag.OrderId = "order-" + Guid.NewGuid().ToString();
            return View();
        }

        public IActionResult Success()
        {
            return View();
        }

        #region Paypal payment
        [HttpPost("/Booking/create-paypal-order")]
        public async Task<IActionResult> CreatPayment(CancellationToken cancellationToken)
        {
            string Amount = HttpContext.Session.GetString("TotalPrice");
            Console.WriteLine($"Amount: {Amount}");
            var Currency = "USD";
            var PaymentCode = "P124" + DateTime.Now.Ticks.ToString();

            try
            {
                var response = await _paypalClient.CreateOrder(Amount, Currency, PaymentCode);
                Console.WriteLine($"PayPal Response: {JsonConvert.SerializeObject(response)}");

                // Trả về phản hồi chứa các liên kết và orderID
                return Ok(new { orderID = response.id });
            }
            catch (Exception ex)
            {
                var error = new { ex.GetBaseException().Message };
                Console.WriteLine($"Error: {ex.Message}");
                return BadRequest(error);
            }
        }


        [HttpPost("/Booking/capture-paypal-order")]
        public async Task<IActionResult> CapturePayment([FromBody] JsonElement data, CancellationToken cancellationToken)
        {
            var emailClaim = User.FindFirst(ClaimTypes.Email)?.Value;
            Console.WriteLine($"Email: {emailClaim}");
            try
            {
                string orderID = data.GetProperty("orderID").GetString();
                decimal money = decimal.Parse(HttpContext.Session.GetString("TotalPrice"));
                string ticketNumber = HttpContext.Session.GetString("TicketNumber");
                Console.WriteLine($"Ticket Number: {ticketNumber}");

                // Lấy danh sách vé
                var tickets = await service.GetTicketId(ticketNumber);
                Console.WriteLine($"TicketID: {tickets}");

                if (string.IsNullOrEmpty(orderID))
                {
                    Console.WriteLine("Invalid OrderID");
                    return BadRequest(new { Message = "Invalid Order ID." });
                }

                // Gọi API PayPal để capture order
                var response = await _paypalClient.CaptureOrder(orderID);
                Console.WriteLine($"Raw PayPal Response: {JsonConvert.SerializeObject(response)}");

                // Kiểm tra xem phản hồi có chứa thông tin capture không
                if (response?.purchase_units == null || response.purchase_units.Count == 0 ||
                    response.purchase_units[0]?.payments?.captures == null ||
                    !response.purchase_units[0].payments.captures.Any())
                {
                    Console.WriteLine("Capture information is missing in the PayPal response.");
                    return BadRequest(new { Message = "Capture information is missing in the PayPal response." });
                }

                // Duyệt qua tất cả các vé chỉ để xử lý một lần capture
                foreach (var purchaseUnit in response.purchase_units)
                {
                    // Kiểm tra amount trong từng purchase_unit
                    var capture = purchaseUnit.payments?.captures?.FirstOrDefault();
                    if (capture != null && capture.amount != null && decimal.TryParse(capture.amount.value, out decimal captureAmount))
                    {
                        // Nếu capture thành công (trạng thái "COMPLETED"), không cần tạo captureId cho mỗi vé
                        if (capture.status == "COMPLETED")
                        {
                            Console.WriteLine($"Capture ID: {capture.id}");
                            Console.WriteLine($"Capture Amount: {captureAmount}");

                            // Thực hiện transaction cho tất cả các vé
                            foreach (var ticket in tickets)
                            {
                                await service.TransactionTicket(money, capture.id, ticketNumber, emailClaim);
                            }

                            // Tránh việc thực hiện thêm bất kỳ transaction nào sau khi capture thành công
                            break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid or missing capture information.");
                        return BadRequest(new { Message = "Invalid capture data." });
                    }
                }

                return Ok(new { Message = "Payment processed successfully for all tickets." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return BadRequest(new { Message = ex.GetBaseException().Message });
            }
        }



        #endregion

        // End

        [HttpGet]
        [Route("FlightBooking/GetSuggestedPrice/{ScheduleId}/{ClassType}")]
        public async Task<IActionResult> GetSuggestedPrice(int ScheduleId, string ClassType)
        {
            try
            {
                var result = await service.GetSuggestedPrice(ScheduleId, ClassType);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }

        }
    }
}
