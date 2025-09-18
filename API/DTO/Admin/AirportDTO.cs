namespace API.DTO.Admin
{
    public class AirportDTO
    {
        public int AirportId { get; set; }
        public string AirportCode { get; set; }

        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Timezone { get; set; }
    }
}
