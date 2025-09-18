using System.ComponentModel.DataAnnotations;

namespace CLIENT.DTO.Admin
{
    public class AircraftDTO
    {
        [Required(ErrorMessage = "AircraftCode is required.")]
        public string AircraftCode { get; set; }
        [Required(ErrorMessage = "AircraftGeneric is required.")]
        public string AircraftGeneric { get; set; }
    }
}
