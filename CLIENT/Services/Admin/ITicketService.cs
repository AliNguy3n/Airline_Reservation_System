using CLIENT.Models;

namespace CLIENT.Services.Admin
{
    public interface ITicketService
    {
        Task<List<TicketModel>?> GetTickets();
    }
}
