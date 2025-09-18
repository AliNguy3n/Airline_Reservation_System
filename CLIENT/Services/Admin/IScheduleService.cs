using CLIENT.DTO.Admin;
using CLIENT.Models;

namespace CLIENT.Services.Admin
{
    public interface IScheduleService
    {
        Task<List<ScheduleModel>?> GetSchedules();
        Task<ScheduleModel?> GetSchedule(int id);
        Task<ScheduleModel?> PostSchedule(ScheduleDTO dto);
        Task<bool?> PutSchedule(ScheduleDTO dto, int id);
        Task<bool?> DeleteSchedule(int id);
    }
}
