using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Airport
    {
        [Key]
        public int AirportId { get; set; }
        public string? AirportCode { get; set; }

        public string? Name { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Timezone { get; set; }

        public ICollection<Flight> FlightsFrom { get; set; }
        public ICollection<Flight> FlightsTo { get; set; }
    }
}
