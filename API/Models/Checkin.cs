using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace API.Models
{
    public class Checkin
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
        [JsonIgnore]
        public Account Account { get; set; }

    }
}
