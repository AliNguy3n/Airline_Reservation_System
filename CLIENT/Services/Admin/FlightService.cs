using CLIENT.DTO.Admin;
using CLIENT.Models;
using Newtonsoft.Json;
using System.Text;

namespace CLIENT.Services.Admin
{
    public class FlightService : IFlightService
    {
        private readonly HttpClient client;
        private readonly string BASE_URL;
        public FlightService(HttpClient client, IConfiguration config)
        {
            this.client = client;
            this.BASE_URL = config.GetValue<string>("ApiBaseUrls:AdminService");
        }
        // ---------------------------------------------------- Passenger ------------------------------------------
        public async Task<List<AccountWithPassengerDTO>?> GetPassengers()
        {
            var url = $"{BASE_URL}/passenger";
            var passenerJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<List<AccountWithPassengerDTO>?>(passenerJson);
        }

        public async Task<List<TransactionDTO>?> GetTransactions()
        {
            var url = $"{BASE_URL}/transaction";
            var transactionJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<List<TransactionDTO>?>(transactionJson);

        }

        // ---------------------------------------------------- Fligt ------------------------------------------
        public async Task<List<FlightModel>?> GetFlights()
        {
            var url = $"{BASE_URL}/flight";
            string flightJson = await client.GetStringAsync(url);

            return JsonConvert.DeserializeObject<List<FlightModel>?>(flightJson);
        }

        public async Task<FlightModel?> GetFlight(int id)
        {
            var url = $"{BASE_URL}/flight/{id}";
            var flightJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<FlightModel?>(flightJson);
        }

        public async Task<FlightModel?> PostFlight(FlightDTO dto)
        {
            var url = $"{BASE_URL}/flight/create";
            var airportJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(airportJson, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<FlightModel?>(responseJson);
            }
            return null;
        }

        public async Task<bool?> PutFlight(FlightDTO dto, int id)
        {
            Console.WriteLine("Sending PUT request...");
            var url = $"{BASE_URL}/flight/update/{id}";
            var flightJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(flightJson, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(url, content);
            Console.WriteLine($"HTTP Status Code: {response.StatusCode}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool?> DeleteFlight(int id)
        {
            var url = $"{BASE_URL}/flight/delete/{id}";
            var response = await client.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }
    }
}
