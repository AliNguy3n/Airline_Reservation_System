using CLIENT.DTO.Admin;
using CLIENT.Models;

namespace CLIENT.Services.Admin
{
    public interface ISeatsService
    {
        Task<List<SeatsModel>?> GetSeats();
        Task<SeatsModel?> GetSeat(int id);
        Task<bool?> PostSeat(int aircraftId);
        Task<bool?> PutSeat(SeatDTO dto, int id);
        Task<bool?> DeleteSeat(int id);
    }
}
