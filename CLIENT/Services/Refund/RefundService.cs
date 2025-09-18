using CLIENT.Models;
using Newtonsoft.Json;
using System.Text;

namespace CLIENT.Services.Refund
{
    public class RefundService : IRefundService
    {
        readonly HttpClient client;
        private readonly string BASE_URL;

        public RefundService(HttpClient client, IConfiguration configuration)
        {
            this.client = client;
            BASE_URL = configuration.GetValue<string>("ApiBaseUrls:PaymentService");
        }

        public async Task<TransactionModel?> GetTransaction(int ticketid)
        {
            var url = $"{BASE_URL}/get-transaction/{ticketid}";
            var transactionJson = await client.GetStringAsync(url);
            Console.WriteLine($"Transaction Service: {transactionJson}");
            return JsonConvert.DeserializeObject<TransactionModel?>(transactionJson);
        }

        public async Task<bool?> Refund(int ticketid, string paymentstatus, float total, string email, decimal refundAmount)
        {
            var url = $"{BASE_URL}/refund-ticket/{ticketid}/{email}/{refundAmount}/{total}";
            var response = await client.PutAsync(url, null);
            return response.IsSuccessStatusCode;
        }
    }
}
