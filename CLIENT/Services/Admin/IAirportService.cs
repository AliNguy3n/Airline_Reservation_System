using CLIENT.DTO.Admin;
using CLIENT.Models;

namespace CLIENT.Services.Admin
{
    public interface IAirportService
    {
        Task<List<AirportModel>?> GetAirports();
        Task<AirportModel?> GetAirport(int id);
        Task<AirportModel?> PostAirport(AirportDTO dto);
        Task<bool?> PutAirport(AirportDTO dto, int id);
        Task<bool?> DeleteAirport(int id);
    }
}
