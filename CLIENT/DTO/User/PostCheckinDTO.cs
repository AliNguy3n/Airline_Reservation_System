namespace CLIENT.DTO.User
{
    public class PostCheckinDTO
    {
        public string? Location { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public IFormFile Image { get; set; }
        public string? Emotion { get; set; }
        public int AccountId { get; set; }
    }
}
