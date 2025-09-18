using API.Models;

namespace API.DTO
{
    public class RegisterDTO
    {
        public AccountDTO Account { get; set; }
        public PassengerDTO Passenger { get; set; }
    }
}
