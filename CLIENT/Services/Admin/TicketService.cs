using CLIENT.Models;
using Newtonsoft.Json;

namespace CLIENT.Services.Admin
{
    public class TicketService: ITicketService
    {
        private readonly HttpClient client;
        private readonly string BASE_URL;
        public TicketService(HttpClient client, IConfiguration config)
        {
            this.client = client;
            BASE_URL = config.GetValue<string>("ApiBaseUrls:AdminService");
        }

        public async Task<List<TicketModel>?> GetTickets()
        {
            var url = $"{BASE_URL}/tickets";
            string aircraftJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<List<TicketModel>?>(aircraftJson);
        }
    }
}
