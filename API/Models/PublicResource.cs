using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class PublicResource
    {
        [Key]
        public int ResourceID { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Location { get; set; }
        public string? Type { get; set; }
        public string? Title { get; set; }
        public string? Context { get; set; }
        public string? Description { get; set; }
        public bool? Status { get; set; }
        public string? Owner { get; set; }
        public string? URLConnetion { get; set; }
    }
}
