using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models
{
    public class TicketInformation
    {
        [Key] 
        public int Id { get; set; }
        public string? Gender { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly DoB { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Nationality { get; set; }
        [ForeignKey("Ticket")]
        public int TicketId { get; set; } 
    }
}
