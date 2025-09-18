using System.ComponentModel.DataAnnotations;

namespace CLIENT.Models
{
    public class UnitPriceModel
    {
        [Key]
        public int PriceId { get; set; }
        public DateTime? TimeCreated { get; set; }
        public decimal? BusinessRate { get; set; }
        public decimal? PremiumRate { get; set; }
        public decimal? EconomyRate { get; set; }
        public decimal? BaggageRate { get; set; }
        public decimal? PremiumMealRate { get; set; }
        public decimal? BusinessMealRate { get; set; }
        public decimal? EconomyMealRate { get; set; }
        public decimal? LoungePrice { get; set; }
    }
}
