using CLIENT.DTO.Admin;
using CLIENT.Models;
using Newtonsoft.Json;
using System.Text;

namespace CLIENT.Services.Admin
{
    public class AircraftService : IAircraftService
    {
        private readonly HttpClient client;
        private readonly string BASE_URL;
        public AircraftService(HttpClient client, IConfiguration config)
        {
            this.client = client;
            this.BASE_URL = config.GetValue<string>("ApiBaseUrls:AdminService");
        }

        public async Task<List<AircraftModel>?> GetAircrafts()
        {
            var url = $"{BASE_URL}/aircraft";
            string aircraftJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<List<AircraftModel>?>(aircraftJson);
        }


        public async Task<AircraftModel?> GetAircraft(int id)
        {
            var url = $"{BASE_URL}/aircraft/{id}";
            var aircraftJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<AircraftModel?>(aircraftJson);
        }


        public async Task<AircraftModel?> PostAircraft(AircraftDTO dto)
        {
            var url = $"{BASE_URL}/aircraft/create";
            var aircraftJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(aircraftJson, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<AircraftModel?>(responseJson);
            }
            return null;
        }

        public async Task<bool?> PutAircraft(AircraftDTO dto, int id)
        {
            var url = $"{BASE_URL}/aircraft/update/{id}";
            var aircraftJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(aircraftJson, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(url, content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool?> DeleteAircraft(int id)
        {
            var url = $"{BASE_URL}/aircraft/delete/{id}";
            var response = await client.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }
    }
}
