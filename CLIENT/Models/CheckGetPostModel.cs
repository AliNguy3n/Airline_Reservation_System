using CLIENT.DTO.User;

namespace CLIENT.Models
{
    public class CheckGetPostModel
    {
        public List<PostCheckinDTO> Checkins { get; set; } 
        public PostCheckinDTO Checkin { get; set; }
    }
}
