using CLIENT.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLIENT.DTO.Admin
{
    public class TransactionDTO
    {
        public int TransactionId { get; set; }
        public float Total { get; set; }
        public string? PaymentMethod { get; set; }
        public TicketModel Ticket { get; set; }
    }
}
