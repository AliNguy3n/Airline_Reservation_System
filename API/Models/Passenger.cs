using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace API.Models
{
    public class Passenger
    {
        [Key]
        public int PassengerId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public bool Gender { get; set; }
        public int Age { get; set; }
        public string? CreditCardNumber { get; set; }
        public int SkyMiles { get; set; }

        [JsonIgnore]
        public ICollection<Account> Accounts { get; set; }
        public ICollection<Ticket> Tickets { get; set; }
    }
}
