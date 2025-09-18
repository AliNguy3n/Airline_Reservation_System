using CLIENT.DTO;
using CLIENT.Models;
using CLIENT.DTO.FlightBooking;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace CLIENT.Services.AirlineHome
{
    public class AirlineHomeService : IAirlineHomeService
    {
        private readonly HttpClient client;
        private readonly string URL_BASE;

        public AirlineHomeService(HttpClient client, IConfiguration config)
        {
            this.client = client;
            this.URL_BASE = config.GetValue<string>("ApiBaseUrls:AirlineHomeService");
        }


        //Author: AliNguy3n
        // Phương thức get Tất cả các điểm xuất phát từ API
        public async Task<List<AirportModel>> GetDeparture()
        {
            var url = $"{URL_BASE}/AllDepartures";

            var response = await client.GetStringAsync(url);

            if (response == null)
            {
                return null;
            }

            return JsonConvert.DeserializeObject<List<AirportModel>>(response);
        }

        //Author: AliNguy3n
        // Phương thức get Tất cả các điểm đến từ API
        public async Task<List<AirportModel>> GetArrival()
        {
            var url = $"{URL_BASE}/AllArrivals";

            var response = await client.GetStringAsync(url);

            if (response == null)
            {
                return null;
            }

            return JsonConvert.DeserializeObject<List<AirportModel>>(response);
        }

        // Checkin Flight

        public async Task<List<TicketInfoDTO?>> GetCheckinFlight(CheckinDTO dto)
        {
            var url = $"{URL_BASE}/get-ticket-checkin";
            var infoJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(infoJson, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            Console.WriteLine(response);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{responseJson}");
                return JsonConvert.DeserializeObject<List<TicketInfoDTO?>>(responseJson);
            }
            return null;
        }

        // Flight Status

        public async Task<List<TicketInfoDTO?>> GetTicketInfo(FlightStatusDTO dto)
        {
            var url = $"{URL_BASE}/get-ticket-info";
            var infoJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(infoJson, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            Console.WriteLine(response);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{responseJson}");
                return JsonConvert.DeserializeObject<List<TicketInfoDTO?>>(responseJson);
            }
            return null;
        }
    }
}
