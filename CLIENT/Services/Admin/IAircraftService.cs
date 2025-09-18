using CLIENT.DTO.Admin;
using CLIENT.Models;

namespace CLIENT.Services.Admin
{
    public interface IAircraftService
    {
        Task<List<AircraftModel>?> GetAircrafts();
        Task<AircraftModel?> GetAircraft(int id);
        Task<AircraftModel?> PostAircraft(AircraftDTO dto);
        Task<bool?> PutAircraft(AircraftDTO dto, int id);
        Task<bool?> DeleteAircraft(int id);
    }
}
