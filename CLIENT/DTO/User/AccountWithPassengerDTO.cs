using CLIENT.Models;
using Newtonsoft.Json;

namespace CLIENT.DTO.User
{
    public class AccountWithPassengerDTO
    {
        public AccountModel Account { get; set; }
        public PassengerModel Passenger { get; set; }
    }
}
