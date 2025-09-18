using CLIENT.DTO.Admin;
using CLIENT.Models;

namespace CLIENT.Services.Admin
{
    public interface IFlightService
    {

        // Passenger
        Task<List<AccountWithPassengerDTO>?> GetPassengers();
        Task<List<TransactionDTO>?> GetTransactions();

        // Flight
        Task<List<FlightModel>?> GetFlights();
        Task<FlightModel?> GetFlight(int id);
        Task<FlightModel?> PostFlight(FlightDTO dto);
        Task<bool?> PutFlight(FlightDTO dto, int id);
        Task<bool?> DeleteFlight(int id);
    }
}
