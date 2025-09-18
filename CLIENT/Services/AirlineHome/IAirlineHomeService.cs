using CLIENT.DTO.FlightBooking;
using CLIENT.Models;

namespace CLIENT.Services.AirlineHome
{
    public interface IAirlineHomeService
    {
        Task<List<AirportModel>> GetDeparture();
        Task<List<AirportModel>> GetArrival();

        // Checkin Flight
        Task<List<TicketInfoDTO?>> GetCheckinFlight(CheckinDTO dto);

        // Flight Status
        Task<List<TicketInfoDTO?>> GetTicketInfo(FlightStatusDTO dto);
    }
}
