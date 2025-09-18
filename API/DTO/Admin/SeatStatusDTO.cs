namespace API.DTO.Admin
{
    public class SeatStatusDTO
    {
        public int SeatId { get; set; }
        public string Class { get; set; }
        public string SColumns { get; set; }
        public int SRows { get; set; }
        public int? TicketId { get; set; }
    }
}

