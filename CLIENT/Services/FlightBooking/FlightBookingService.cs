using CLIENT.DTO.FlightBooking;
using CLIENT.Models;
using Microsoft.AspNetCore.Mvc;

using System.Text;
using System.Text.Json;

namespace CLIENT.Services.FlightBooking
{
    public class FlightBookingService : IFlightBookingService
    {
        readonly HttpClient client;
        private readonly string BASE_URL;
        private readonly string BASE_URL_PAYMENT;

        public FlightBookingService(HttpClient client, IConfiguration configuration)
        {
            this.client = client;
            BASE_URL = configuration.GetValue<string>("ApiBaseUrls:BookingService");
            BASE_URL_PAYMENT = configuration.GetValue<string>("ApiBaseUrls:PaymentService");
        }



        public async Task<List<FlightBookingDTO>> FindFlight(string flightType, int passenger, string departure, string arrival, DateOnly departure_date, DateOnly return_date)
        {
            var departureDateString = departure_date.ToString("yyyy-MM-dd");
            var url = $"{BASE_URL}/findflights?" +
                      $"&departure={departure}" +
                      $"&arrival={arrival}" +
                      $"&departure_date={departureDateString}";
            if (return_date != default(DateOnly))
            {
                var returnDateString = return_date.ToString("yyyy-MM-dd");
                url += $"&return_date={returnDateString}";
            }
            try
            {
                var response = await client.GetAsync(url);

                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"HTTP Status Code: {response.StatusCode}");
                Console.WriteLine($"Response Content: {jsonResponse}");
                var single = JsonSerializer.Deserialize<List<FlightBookingSingleDTO>>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<FlightBookingSingleDTO>();

                Console.WriteLine($"Response: {jsonResponse}");
                var result = new List<FlightBookingDTO>();
                foreach (var flight in single)
                {
                    var businessPrice = await GetSuggestedPrice(flight.ScheduleId, "Business");
                    var premiumPrice = await GetSuggestedPrice(flight.ScheduleId, "Premium");
                    var economyPrice = await GetSuggestedPrice(flight.ScheduleId, "Economy");
                    var item = new FlightBookingDTO
                    {
                        ScheduleId1 = flight.ScheduleId,
                        FlightDate1 = flight.FlightDate,
                        BoadingTime1 = flight.BoadingTime,
                        FlightName1 = flight.FlightCode,
                        AircraftGeneric1 = flight.AircraftGeneric,
                        FromAirport1 = flight.FromAirport,
                        FromCity1 = flight.FromCity,
                        FromCountry1 = flight.FromCountry,
                        ToAirport1 = flight.ToAirport,
                        ToCity1 = flight.ToCity,
                        ToCountry1 = flight.ToCountry,
                        EstimatedTime1 = flight.EstimatedTime,
                        Distance1 = flight.Distance,
                        AvailableBusinessSeats1 = flight.BusinessSeatsAvailable,
                        AvailablePremiumSeats1 = flight.PremiumSeatsAvailable,
                        AvailableEconomySeats1 = flight.EconomySeatsAvailable,
                        BusinessRate = (int)businessPrice,
                        PremiumRate = (int)premiumPrice,
                        EconomyRate = (int)economyPrice,
                        ScheduleId2 = null,
                        FlightDate2 = null,
                        BoadingTime2 = flight.BoadingTime,
                        FlightName2 = null,
                        AircraftGeneric2 = null,
                        FromAirport2 = null,
                        FromCity2 = null,
                        FromCountry2 = null,
                        ToAirport2 = null,
                        ToCity2 = null,
                        ToCountry2 = null,
                        EstimatedTime2 = flight.EstimatedTime,
                        Distance2 = null,
                        AvailableBusinessSeats2 = null,
                        AvailablePremiumSeats2 = null,
                        AvailableEconomySeats2 = null,
                    };
                    result.Add(item);
                }
                Console.WriteLine(result);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return new List<FlightBookingDTO>();
            }

        }




        public async Task<string> GetSeatsStatus(int ScheduleId)
        {
            try
            {
                var url = $"{BASE_URL}/SeatStatus/{ScheduleId}";

                // Gửi yêu cầu GET tới API
                var response = await client.GetAsync(url);

                // Kiểm tra phản hồi từ API
                if (!response.IsSuccessStatusCode)
                {
                    // Trả về thông báo lỗi dưới dạng chuỗi JSON
                    return $"{{\"error\": \"Failed to fetch seat status. HTTP Status: {(int)response.StatusCode}\"}}";
                }

                // Lấy nội dung JSON từ phản hồi
                var jsonData = await response.Content.ReadAsStringAsync();

                // Trả về dữ liệu JSON
                return jsonData;
            }
            catch (Exception ex)
            {
                // Trả về lỗi dưới dạng JSON nếu có ngoại lệ
                return $"{{\"error\": \"An error occurred: {ex.Message}\"}}";
            }
        }

        public async Task<string> GetFlightInfo(int ScheduleId)
        {
            try
            {
                var url = $"{BASE_URL}/FlightInfo/{ScheduleId}";

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return $"{{\"error\": \"Failed to fetch seat status. HTTP Status: {(int)response.StatusCode}\"}}";
                }

                var jsonData = await response.Content.ReadAsStringAsync();

                return jsonData;
            }
            catch (Exception ex)
            {
                return $"{{\"error\": \"An error occurred: {ex.Message}\"}}";
            }
        }

        public async Task<string> SubmitFlight(BookingViewModel model, string triptype)
        {
            var passengerlist = model.Passengers;
            var schedulelist = model.ScheduleIds;
            var urlRegisterPassenger = $"{BASE_URL}/RegisterPassenger";
            var urlRegisterTicket = $"{BASE_URL}/RegisterTicket/{triptype}";
            var ticketNumber = GenerateRandomString();
            Console.WriteLine("ticketnumber:" + ticketNumber);
            var passengerIdList = new List<int>();
<<<<<<< HEAD
            
=======

>>>>>>> b5b9186 (Done-Latest)
            try
            {
                //Tạo Passenger
                var passengerTasks = passengerlist.Select(async item =>
                {
                    item.TicketNumber = ticketNumber;
                    var passengerJson = JsonSerializer.Serialize(item);
                    var passengerContent = new StringContent(passengerJson, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(urlRegisterPassenger, passengerContent);

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"Error while registering passenger: {response.StatusCode}");
                    }

                    string responseBody = await response.Content.ReadAsStringAsync();
                    int number = JsonSerializer.Deserialize<int>(responseBody);
                    item.PassengerId = number;
                    passengerIdList.Add(number);
                    Console.WriteLine("Passenger ID:" + number);
                });

                await Task.WhenAll(passengerTasks);
                //Tạo ticket
                var ticketTasks = schedulelist
                .SelectMany((schedule, i) =>
                {
                    if (string.Equals(schedule, "0"))
                        return Enumerable.Empty<Task>();

                    var currentScheduleId = Convert.ToInt32(schedule);

                    return passengerlist.Select(async item =>
                    {
                        item.ScheduleId = currentScheduleId;

                        if (i >= 2)
                        {
                            item.DepartureSeat = item.ReturnSeat;
                        }

                        var ticketJson = JsonSerializer.Serialize(item);
                        var ticketContent = new StringContent(ticketJson, Encoding.UTF8, "application/json");
                        var response = await client.PostAsync(urlRegisterTicket, ticketContent);

                        if (!response.IsSuccessStatusCode)
                        {
                            throw new Exception($"Error while registering ticket: {response.StatusCode}");
                        }

                        string responseBody = await response.Content.ReadAsStringAsync();
                    });
                });

                await Task.WhenAll(ticketTasks);

                return ticketNumber;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }


        }

        public async Task<List<TicketModel>> GetTicketsByNumber(string ticketNumber)
        {
            var url = $"{BASE_URL}/GetTicketsByNumber/{ticketNumber}";

            try
            {
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return new List<TicketModel>();
                }

                var responseBody = await response.Content.ReadAsStringAsync();

                var tickets = JsonSerializer.Deserialize<List<TicketModel>>(responseBody, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                });

                return tickets ?? new List<TicketModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while fetching tickets: {ex.Message}");
                return new List<TicketModel>();
            }
        }

        public async Task<decimal> GetPaymentTicketAsync(string ticketNumber)
        {
            try
            {

                var url = $"{BASE_URL}/Payment/{ticketNumber}";

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Failed to fetch payment information. StatusCode: {response.StatusCode}, Reason: {response.ReasonPhrase}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();

                if (decimal.TryParse(responseContent, out var paymentAmount))
                {
                    return paymentAmount;
                }

                throw new InvalidCastException($"Unable to convert the response '{responseContent}' to a decimal.");
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public static string GenerateRandomString()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, 8)
                                        .Select(s => s[random.Next(s.Length)])
                                        .ToArray());
        }



        // Payment
        public async Task<List<TicketModel?>> GetTicketId(string ticketnumber)
        {
            var url = $"{BASE_URL_PAYMENT}/get-ticketid/{ticketnumber}";
            var tickets = await client.GetFromJsonAsync<List<TicketModel?>>(url);
            return tickets;
        }


        public async Task<bool?> TransactionTicket(decimal totalprice, string captureid, string ticketnumber, string email)
        {
            var url = $"{BASE_URL_PAYMENT}/transcation-ticket/{email}/{ticketnumber}/{totalprice}/{captureid}";
            var response = await client.PutAsync(url, null);
            Console.WriteLine($"Call API : {url} with payload : {response}");
            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<decimal> GetSuggestedPrice(int scheduleId, string classType)
        {
            var url = $"{BASE_URL}/GetSuggestedPrice/{scheduleId}/{classType}";
            var response = await client.GetStringAsync(url);
            if (decimal.TryParse(response, out var suggestedPrice))
            {
                return suggestedPrice;
            }

            throw new Exception("Unable to parse suggested price from response.");

        }
    }
}
