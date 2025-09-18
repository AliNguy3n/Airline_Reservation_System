using CLIENT.DTO.Admin;
using CLIENT.Models;
using Newtonsoft.Json;
using System.Text;

namespace CLIENT.Services.Admin
{
    public class AirportService : IAirportService
    {
        private readonly HttpClient client;
        private readonly string BASE_URL;
        public AirportService(HttpClient client, IConfiguration config)
        {
            this.client = client;
            this.BASE_URL = config.GetValue<string>("ApiBaseUrls:AdminService");
        }

        public async Task<List<AirportModel>?> GetAirports()
        {
            var url = $"{BASE_URL}/airport";
            string airportJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<List<AirportModel>?>(airportJson);
        }

        public async Task<AirportModel?> GetAirport(int id)
        {
            var url = $"{BASE_URL}/airport/{id}";
            var airportJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<AirportModel?>(airportJson);
        }

        public async Task<AirportModel?> PostAirport(AirportDTO dto)
        {
            var url = $"{BASE_URL}/airport/create";
            var airportJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(airportJson, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<AirportModel?>(responseJson);
            }
            return null;
        }

        public async Task<bool?> PutAirport(AirportDTO dto, int id)
        {
            var url = $"{BASE_URL}/airport/update/{id}";
            var airportJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(airportJson, Encoding.UTF8 , "application/json");
            var response = await client.PutAsync(url, content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool?> DeleteAirport(int id)
        {
            var url = $"{BASE_URL}/airport/delete/{id}";
            var response = await client.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }
    }
}
