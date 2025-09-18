using API.Models;

namespace API.DTO
{
    public class AccountWithPassengerDTO
    {
        public Account Account { get; set; }
        public Passenger Passenger { get; set; }
    }
}
