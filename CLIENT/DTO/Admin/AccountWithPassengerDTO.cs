using CLIENT.Models;
using Newtonsoft.Json;

namespace CLIENT.DTO.Admin
{
    public class AccountWithPassengerDTO
    {
        public string TicketNumber { get; set; }
        public string Status { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime TicketTime { get; set; }
        public DateTime? PaymentTime { get; set; }
        public PassengerModel Passenger { get; set; }

    }
}
