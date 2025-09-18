using System.ComponentModel.DataAnnotations;

namespace CLIENT.Models
{
    public class AirportModel
    {
        [Key]
        public int AirportId { get; set; }
        public string AirportCode { get; set; }

        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Timezone { get; set; }

        public ICollection<FlightModel> FlightsFrom { get; set; }
        public ICollection<FlightModel> FlightsTo { get; set; }
    }
}
