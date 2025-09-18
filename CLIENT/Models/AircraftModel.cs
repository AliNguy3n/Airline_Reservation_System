using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLIENT.Models
{
    public class AircraftModel
    {
        [Key]
        public int AircraftId { get; set; }
        [Required(ErrorMessage = "AircraftCode is required.")]
        public string AircraftCode { get; set; }
        [Required(ErrorMessage = "AircraftGeneric is required.")]
        public string AircraftGeneric { get; set; }

    }
}
