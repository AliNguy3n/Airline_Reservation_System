using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLIENT.Models
{
    public class SeatsModel
    {
        [Key]
        public int SeatId { get; set; }

        [ForeignKey("Aircraft")]
        public int AircraftId { get; set; }
        public AircraftModel Aircraft { get; set; }

        public string Class { get; set; }
        public int SRows { get; set; }
        public string SColumns { get; set; }
    }
}
