using CLIENT.DTO.Admin;
using CLIENT.Models;
using Newtonsoft.Json;
using System.Text;

namespace CLIENT.Services.Admin
{
    public class ScheduleService : IScheduleService
    {
        private readonly HttpClient client;
        private readonly string BASE_URL;
        public ScheduleService(HttpClient client, IConfiguration config)
        {
            this.client = client;
            this.BASE_URL = config.GetValue<string>("ApiBaseUrls:AdminService");
        }

        public async Task<List<ScheduleModel>?> GetSchedules()
        {
            var url = $"{BASE_URL}/schedule";
            string scheduleJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<List<ScheduleModel>?>(scheduleJson);
        }

        public async Task<ScheduleModel?> GetSchedule(int id)
        {
            var url = $"{BASE_URL}/schedule/{id}";
            var scheduleJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<ScheduleModel?>(scheduleJson);
        }

        public async Task<ScheduleModel?> PostSchedule(ScheduleDTO dto)
        {
            var url = $"{BASE_URL}/schedule/create";
            var scheduleJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(scheduleJson, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ScheduleModel?>(responseJson);
            }
            return null;
        }

        public async Task<bool?> PutSchedule(ScheduleDTO dto, int id)
        {
            var url = $"{BASE_URL}/schedule/update/{id}";
            var scheduleJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(scheduleJson, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(url, content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool?> DeleteSchedule(int id)
        {
            var url = $"{BASE_URL}/schedule/delete/{id}";
            var response = await client.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }
    }
}
