using CLIENT.DTO.Admin;
using CLIENT.Models;
using Newtonsoft.Json;
using System.Text;

namespace CLIENT.Services.Admin
{
    public class SeatsService : ISeatsService
    {
        private readonly HttpClient client;
        private readonly string BASE_URL;
        public SeatsService(HttpClient client, IConfiguration config)
        {
            this.client = client;
            this.BASE_URL = config.GetValue<string>("ApiBaseUrls:AdminService");
        }

        public async Task<List<SeatsModel>?> GetSeats()
        {
            var url = $"{BASE_URL}/seats";
            string seatJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<List<SeatsModel>?>(seatJson);
        }


        public async Task<SeatsModel?> GetSeat(int id)
        {
            var url = $"{BASE_URL}/seats/{id}";
            var seatJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<SeatsModel?>(seatJson);
        }


        public async Task<bool?> PostSeat(int aircraftId)
        {
            var url = $"{BASE_URL}/seats/create/{aircraftId}";
            var seatJson = JsonConvert.SerializeObject(aircraftId);
            var content = new StringContent(seatJson, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool?> PutSeat(SeatDTO dto, int id)
        {
            var url = $"{BASE_URL}/seats/update/{id}";
            var seatJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(seatJson, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(url, content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool?> DeleteSeat(int id)
        {
            var url = $"{BASE_URL}/seats/delete/{id}";
            var response = await client.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }
    }
}
