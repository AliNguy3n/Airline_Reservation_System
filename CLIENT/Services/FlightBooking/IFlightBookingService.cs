using CLIENT.DTO.FlightBooking;
using CLIENT.Models;

namespace CLIENT.Services.FlightBooking
{
    public interface IFlightBookingService
    {
        Task<List<FlightBookingDTO>> FindFlight(string flightType, int passenger, string departure, string arrival, DateOnly departure_date, DateOnly return_date);
        Task<string> GetSeatsStatus(int ScheduleId);
        Task<string> GetFlightInfo(int ScheduleId);
        Task<string> SubmitFlight(BookingViewModel model, string triptype);
        Task<List<TicketModel>> GetTicketsByNumber(string ticketNumber);
        Task<decimal> GetPaymentTicketAsync(string ticketNumber);

        // Payment
        Task<List<TicketModel?>> GetTicketId(string ticketnumber);
        Task<bool?> TransactionTicket(decimal totalprice, string captureid, string ticketnumber, string email);
        Task<decimal> GetSuggestedPrice(int scheduleId, string classType);
    }
}