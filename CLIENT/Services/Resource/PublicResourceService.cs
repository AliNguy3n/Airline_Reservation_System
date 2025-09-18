namespace CLIENT.Services.Resource
{
    public class PublicResourceService : IPublicResourceService
    {
        readonly HttpClient client;
        private readonly string BASE_URL;

        public PublicResourceService(HttpClient client, IConfiguration config)
        {
            this.client = client;
            this.BASE_URL = config.GetValue<string>("ApiBaseUrls:PublicResourceService");
        }

        public async Task<(byte[] ImageBytes, string ContentType)> GetImage(string img)
        {
            var URL = $"{BASE_URL}/img/{img}";

            var response = await client.GetAsync(URL);

            if (response.IsSuccessStatusCode)
            {
                var contenType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                return (imageBytes, contenType);
            }
            return (null, null);
        }
    }
}
