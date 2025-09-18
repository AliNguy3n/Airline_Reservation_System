namespace CLIENT.Services.Resource
{
    public interface IPublicResourceService
    {
        Task<(byte[] ImageBytes, string ContentType)> GetImage(string img);
    }
}
