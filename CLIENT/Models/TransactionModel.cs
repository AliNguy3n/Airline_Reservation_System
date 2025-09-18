using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLIENT.Models
{
    public class TransactionModel
    {
        public int TransactionId { get; set; }
        public int TicketId { get; set; }
        public TicketModel Ticket { get; set; }
        public float Total { get; set; }
        public string? CaptureId { get; set; }

    }
}
