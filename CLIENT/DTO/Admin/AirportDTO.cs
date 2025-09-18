using System.ComponentModel.DataAnnotations;

namespace CLIENT.DTO.Admin
{
    public class AirportDTO
    {
        [Required(ErrorMessage = "AirportCode is required.")]
        public string AirportCode { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; }

        [Required(ErrorMessage = "Country is required.")]
        public string Country { get; set; }
        [Required(ErrorMessage = "Timezone is required.")]
        public string Timezone { get; set; }
    }
}
