using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API.Models
{
    public class Account
    {
        [Key]
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Verifylink { get; set; }
        public string? Role { get; set; }

        [ForeignKey("Passenger")]
        public int? PassengerId { get; set; }
        [JsonIgnore]
        public Passenger Passenger { get; set; }

        public bool Status { get; set; }
    }
}
