using CLIENT.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLIENT.Models
{
    public class CheckinModel
    {
        [Key]
        public int CheckinId { get; set; }
        public string? Location { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        public string? Emotion { get; set; }

        [ForeignKey("Account")]
        public int AccountId { get; set; } 
        public AccountModel Account { get; set; }

    }
}
